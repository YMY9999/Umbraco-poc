using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using POC.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Extensions;

namespace POC.Controllers;

public class NewsListingController : RenderController
{
    private const int DefaultSlideCount = 4;
    private readonly IPublishedValueFallback _fallback;

    public NewsListingController(
        ILogger<NewsListingController> logger,
        ICompositeViewEngine viewEngine,
        IUmbracoContextAccessor umbracoContextAccessor,
        IPublishedValueFallback fallback)
        : base(logger, viewEngine, umbracoContextAccessor)
    {
        _fallback = fallback;
    }

    public override IActionResult Index()
    {
        var newsListing = (NewsListing)CurrentPage!;
        var dateFilter = new DateFilter(Request.Query["from"], Request.Query["to"]);

        // 1. Get all news, keep the ones inside the dates, newest first.
        var news = (newsListing.Children<NewsItem>() ?? [])
            .Where(x => dateFilter.Matches(x.PublishedDate))
            .OrderByDescending(x => x.PublishedDate)
            .ToList();

        // 2. Work out the pages from what is left.
        var pager = new Pager(Request.Query[Pager.QueryKey], newsListing.ItemsPerPage, news.Count);

        // 3. The carousel shows the latest news. The editor turns it on or off and sets how many slides it has (4 if empty).
        //    It is also hidden while filtering and on page 2 onwards, so visitors see their results straight away.
        var slideCount = newsListing.NumberOfSlides > 0 ? newsListing.NumberOfSlides : DefaultSlideCount;
        var showCarousel = newsListing.ShowCarousel && !dateFilter.IsActive && pager.CurrentPage == 1;
        var slides = showCarousel
            ? (newsListing.Children<NewsItem>() ?? [])
                .OrderByDescending(x => x.PublishedDate)
                .Take(slideCount)
                .Select(x => new FeaturedSlide(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 1600, height: 600)))
                .ToList()
            : [];

        // 4. Take only the items for the current page.
        var model = new NewsListingViewModel(newsListing, _fallback)
        {
            DateFilter = dateFilter,
            Pager = pager,
            FeaturedSlides = slides,
            Items = news
                .Skip(pager.Skip)
                .Take(pager.PageSize)
                .Select(x => new CardViewModel(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 600, height: 340), x.Summary, x.PublishedDate))
                .ToList()
        };

        return CurrentTemplate(model);
    }
}
