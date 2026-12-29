using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Cms.Web.Website.Controllers;
using Umbraco.Extensions;

namespace POC.Controllers;

public class SearchController : SurfaceController
{
    public SearchController(
        IUmbracoContextAccessor umbracoContextAccessor,
        IUmbracoDatabaseFactory databaseFactory,
        ServiceContext services,
        AppCaches appCaches,
        IProfilingLogger profilingLogger,
        IPublishedUrlProvider publishedUrlProvider)
        : base(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger, publishedUrlProvider)
    {
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(string? searchText)
    {
        var searchPage = CurrentPage?.Root()?.FirstChild<SearchPage>();
        if (searchPage is null)
        {
            return RedirectToCurrentUmbracoPage();
        }

        // Encode the address, because redirects can't contain raw Arabic letters.
        var path = new Uri(searchPage.Url(mode: UrlMode.Absolute)).AbsolutePath;
        var query = QueryString.Create("q", searchText?.Trim() ?? string.Empty);

        return LocalRedirect(path + query);
    }
}
