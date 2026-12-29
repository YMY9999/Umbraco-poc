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
    private const int DefaultSlideCount = 4;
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
        var homePage = (HomePage)CurrentPage!;
        var mediaCenter = homePage.FirstChild<MediaCenter>();
        var newsListing = mediaCenter?.FirstChild<NewsListing>();
        var eventsListing = mediaCenter?.FirstChild<EventsListing>();

        var news = (newsListing?.Children<NewsItem>() ?? []).OrderByDescending(x => x.PublishedDate).ToList();
        var events = (eventsListing?.Children<EventItem>() ?? []).OrderByDescending(x => x.PublishedDate).ToList();

        // The editor turns the carousel on or off and sets how many slides it has (4 if empty).
        // Half of them are the latest news and half the latest events. An odd number gives news one more.
        var slideCount = !homePage.ShowCarousel ? 0
            : homePage.NumberOfSlides > 0 ? homePage.NumberOfSlides
            : DefaultSlideCount;
        var eventSlideCount = slideCount / 2;
        var newsSlideCount = slideCount - eventSlideCount;

        var newsSlides = news.Take(newsSlideCount)
            .Select(x => new FeaturedSlide(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 1600, height: 600)));
        var eventSlides = events.Take(eventSlideCount)
            .Select(x => new FeaturedSlide(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 1600, height: 600)));

        var latestNews = news
            .Take(LatestCount)
            .Select(x => new CardViewModel(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 600, height: 340), x.Summary, x.PublishedDate))
            .ToList();

        var latestEvents = events
            .Take(LatestCount)
            .Select(x => new CardViewModel(x.Name, x.Url(), x.MainImage?.GetCropUrl(width: 600, height: 340), x.Summary, x.EventDate))
            .ToList();

        var model = new HomePageViewModel(homePage, _fallback)
        {
            FeaturedSlides = newsSlides.Concat(eventSlides).ToList(),
            LatestNews = latestNews,
            LatestEvents = latestEvents,
            NewsListingUrl = newsListing?.Url(),
            EventsListingUrl = eventsListing?.Url()
        };

        return CurrentTemplate(model);
    }
}