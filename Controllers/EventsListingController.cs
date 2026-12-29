using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using POC.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;

namespace POC.Controllers;

public class EventsListingController : RenderController
{
    private readonly IPublishedValueFallback _fallback;

    public EventsListingController(
        ILogger<EventsListingController> logger,
        ICompositeViewEngine viewEngine,
        IUmbracoContextAccessor umbracoContextAccessor,
        IPublishedValueFallback fallback)
        : base(logger, viewEngine, umbracoContextAccessor)
    {
        _fallback = fallback;
    }

    public override IActionResult Index()
    {
        var eventsListing = (EventsListing)CurrentPage!;
        var dateFilter = new DateFilter(Request.Query["from"], Request.Query["to"]);
        var searchText = Request.Query["q"].ToString().Trim();
        var words = searchText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // 1. Get all events, keep the ones that match the dates and the text, latest event date first.
        var events = (eventsListing.Children<EventItem>() ?? [])
            .Where(x => dateFilter.Matches(x.EventDate))
            .Where(x => ContainsAll(x, words))
            .OrderByDescending(x => x.EventDate)
            .ToList();

        // 2. Work out the pages from what is left.
        var pager = new Pager(Request.Query[Pager.QueryKey], eventsListing.ItemsPerPage, events.Count);

        // 3. Take only the items for the current page.
        var model = new EventsListingViewModel(eventsListing, _fallback)
        {
            DateFilter = dateFilter,
            SearchText = searchText,
            Pager = pager,
            Items = events
                .Skip(pager.Skip)
                .Take(pager.PageSize)
                .Select(x => new CardViewModel(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 600, height: 340), x.Summary, x.EventDate))
                .ToList()
        };

        return CurrentTemplate(model);
    }

    // True when every word appears somewhere in the event's name, summary or body text.
    private static bool ContainsAll(EventItem item, string[] words)
    {
        var body = Regex.Replace(item.BodyText?.ToString() ?? string.Empty, "<[^>]*>", " ");
        var text = $"{item.Name} {item.Summary} {body}";

        return words.All(word => text.Contains(word, StringComparison.OrdinalIgnoreCase));
    }
}
