using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Api.Management.Controllers;
using Umbraco.Cms.Api.Management.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Web.Common.Authorization;

namespace POC.Controllers;

public record ContentStats(int Published, int Unpublished, int Total);

// Backoffice only: gives the Content Status dashboard its numbers.
[ApiVersion("1.0")]
[VersionedApiBackOfficeRoute("content-stats")]
[Authorize(Policy = AuthorizationPolicies.SectionAccessContent)]
public class ContentStatsController(IContentService contentService) : ManagementApiControllerBase
{
    [HttpGet]
    [ProducesResponseType<ContentStats>(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        // Count() also includes the Recycle Bin, so take those pages out.
        contentService.GetPagedContentInRecycleBin(0, 1, out var inRecycleBin);

        var total = contentService.Count() - (int)inRecycleBin;
        var published = contentService.CountPublished();

        return Ok(new ContentStats(published, total - published, total));
    }
}
