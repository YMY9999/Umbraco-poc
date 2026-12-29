using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Web.Common.PublishedModels;

namespace POC.Models;

public class EventsListingViewModel : EventsListing
{
    public EventsListingViewModel(IPublishedContent content, IPublishedValueFallback fallback)
        : base(content, fallback)
    {
    }

    public IReadOnlyList<FeaturedSlide> FeaturedSlides { get; init; } = [];
    public IReadOnlyList<CardViewModel> Items { get; init; } = [];
    public required Pager Pager { get; init; }
    public required DateFilter DateFilter { get; init; }
    public string SearchText { get; init; } = string.Empty;
}
