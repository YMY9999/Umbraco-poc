using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Web.Common.PublishedModels;

namespace POC.Models;

public class SearchPageViewModel : SearchPage
{
    public SearchPageViewModel(IPublishedContent content, IPublishedValueFallback fallback)
        : base(content, fallback)
    {
    }

    public string SearchText { get; init; } = string.Empty;
    public IReadOnlyList<CardViewModel> Results { get; init; } = [];
    public required Pager Pager { get; init; }
}
