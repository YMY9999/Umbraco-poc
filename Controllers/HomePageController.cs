using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using POC.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco.Cms.Web.Common.PublishedModels;

namespace POC.Controllers;

public class HomePageController : RenderController
{
    private const int LatestCount = 3;
    private readonly IPublishedValueFallback _fallback;

    public HomePageController(
        ILogger<HomePageController> logger,
        ICompositeViewEngine viewEngine,
        IUmbracoContextAccessor umbracoContextAccessor,
        IPublishedValueFallback fallback)
        : base(logger, viewEngine, umbracoContextAccessor)
    {
        _fallback = fallback;
    }

    public override IActionResult Index()
    {
        var mediaCenter = CurrentPage!.FirstChild<MediaCenter>();
        var newsListing = mediaCenter?.FirstChild<NewsListing>();
        var eventsListing = mediaCenter?.FirstChild<EventsListing>();

        var latestNews = (newsListing?.Children<NewsItem>() ?? [])
            .OrderByDescending(x => x.PublishedDate)
            .Take(LatestCount)
            .Select(x => new CardViewModel(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 600, height: 340), x.Summary, x.PublishedDate))
            .ToList();

        var latestEvents = (eventsListing?.Children<EventItem>() ?? [])
            .OrderByDescending(x => x.PublishedDate)
            .Take(LatestCount)
            .Select(x => new CardViewModel(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 600, height: 340), x.Summary, x.EventDate))
            .ToList();

        var model = new HomePageViewModel(CurrentPage!, _fallback)
        {
            LatestNews = latestNews,
            LatestEvents = latestEvents,
            NewsListingUrl = newsListing?.Url(),
            EventsListingUrl = eventsListing?.Url()
        };

        return CurrentTemplate(model);
    }
}