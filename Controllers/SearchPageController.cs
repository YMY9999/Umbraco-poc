using System.Globalization;
using System.Text.RegularExpressions;
using Examine;
using Examine.Lucene.Providers;
using Examine.Lucene.Search;
using Examine.Search;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using POC.Models;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;

namespace POC.Controllers;

public class SearchPageController : RenderController
{
    private readonly IExamineManager _examineManager;
    private readonly IPublishedValueFallback _fallback;

    public SearchPageController(
        ILogger<SearchPageController> logger,
        ICompositeViewEngine viewEngine,
        IUmbracoContextAccessor umbracoContextAccessor,
        IExamineManager examineManager,
        IPublishedValueFallback fallback)
        : base(logger, viewEngine, umbracoContextAccessor)
    {
        _examineManager = examineManager;
        _fallback = fallback;
    }

    public override IActionResult Index()
    {
        var searchText = Request.Query["q"].ToString().Trim();

        var (results, pager) = Search(searchText, Request.Query[Pager.QueryKey], ((SearchPage)CurrentPage!).ItemsPerPage);

        var model = new SearchPageViewModel(CurrentPage!, _fallback)
        {
            SearchText = searchText,
            Results = results,
            Pager = pager
        };

        return CurrentTemplate(model);
    }

    private (List<CardViewModel> Results, Pager Pager) Search(string searchText, string? requestedPage, int itemsPerPage)
    {
        // Keep only letters and numbers, so special characters can't break the query.
        var words = Regex.Matches(searchText.ToLowerInvariant(), @"[\p{L}\p{N}]+")
            .Select(x => x.Value)
            .Take(10)
            .ToList();

        if (words.Count == 0
            || !_examineManager.TryGetIndex(Constants.UmbracoIndexes.ExternalIndexName, out var index)
            || index.Searcher is not BaseLuceneSearcher searcher)
        {
            return ([], new Pager(requestedPage, itemsPerPage, 0));
        }

        // Each language has its own fields in the index, such as nodeName_en-us and nodeName_ar-eg.
        var culture = CultureInfo.CurrentCulture.Name.ToLowerInvariant();
        string[] fields = [$"nodeName_{culture}", $"summary_{culture}", $"bodyText_{culture}"];

        var newsAndEvents = $"+(__NodeTypeAlias:{NewsItem.ModelTypeAlias} __NodeTypeAlias:{EventItem.ModelTypeAlias})";

        // *word* matches anywhere inside a word, so an Arabic word is found even with a prefix such as "the".
        var wordFilters = words.Select(word => $"+({string.Join(' ', fields.Select(field => $"{field}:*{word}*"))})");

        var query = searcher
            .CreateQuery("content", BooleanOperation.And, searcher.LuceneAnalyzer, new LuceneSearchOptions { AllowLeadingWildcard = true })
            .NativeQuery($"{newsAndEvents} {string.Join(' ', wordFilters)}");

        // Count the matches first, then load only the ones on the current page.
        var totalItems = query.Execute(QueryOptions.SkipTake(0, 1)).TotalItemCount;
        var pager = new Pager(requestedPage, itemsPerPage, totalItems);

        var results = query.Execute(QueryOptions.SkipTake(pager.Skip, pager.PageSize))
            .Select(x => UmbracoContext.Content?.GetById(int.Parse(x.Id, CultureInfo.InvariantCulture)))
            .Select(ToCard)
            .OfType<CardViewModel>()
            .ToList();

        return (results, pager);
    }

    private static CardViewModel? ToCard(IPublishedContent? content) => content switch
    {
        NewsItem x => new CardViewModel(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 600, height: 340), x.Summary, x.PublishedDate),
        EventItem x => new CardViewModel(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 600, height: 340), x.Summary, x.EventDate),
        _ => null
    };
}
