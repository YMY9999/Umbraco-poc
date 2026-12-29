using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Web.Common.PublishedModels;

namespace POC.Models;

public class NewsListingViewModel : NewsListing
{
    public NewsListingViewModel(IPublishedContent content, IPublishedValueFallback fallback)
        : base(content, fallback)
    {
    }

    public IReadOnlyList<FeaturedSlide> FeaturedSlides { get; init; } = [];
    public IReadOnlyList<CardViewModel> Items { get; init; } = [];
    public required Pager Pager { get; init; }
    public required DateFilter DateFilter { get; init; }
}
