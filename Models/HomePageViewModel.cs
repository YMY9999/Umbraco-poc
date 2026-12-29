using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Web.Common.PublishedModels;

namespace POC.Models;

public class HomePageViewModel : HomePage
{
    public HomePageViewModel(IPublishedContent content, IPublishedValueFallback fallback)
        : base(content, fallback)
    {
    }

    public IReadOnlyList<FeaturedSlide> FeaturedSlides { get; init; } = [];
    public IReadOnlyList<CardViewModel> LatestNews { get; init; } = [];
    public IReadOnlyList<CardViewModel> LatestEvents { get; init; } = [];
    public string? NewsListingUrl { get; init; }
    public string? EventsListingUrl { get; init; }
}