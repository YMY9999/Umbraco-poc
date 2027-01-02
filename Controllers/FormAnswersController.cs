using System.Text.Json;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPoco;
using POC.Models;
using Umbraco.Cms.Api.Management.Controllers;
using Umbraco.Cms.Api.Management.Routing;
using Umbraco.Cms.Infrastructure.Scoping;
using Umbraco.Cms.Web.Common.Authorization;

namespace POC.Controllers;

public record SentForm(string FormName, DateTime SentAt, List<FormAnswer> Answers);

// Backoffice only: gives the Form Answers dashboard the newest 100 forms.
[ApiVersion("1.0")]
[VersionedApiBackOfficeRoute("form-answers")]
[Authorize(Policy = AuthorizationPolicies.SectionAccessContent)]
public class FormAnswersController(IScopeProvider scopeProvider) : ManagementApiControllerBase
{
    [HttpGet]
    [ProducesResponseType<IEnumerable<SentForm>>(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        using var scope = scopeProvider.CreateScope(autoComplete: true);

        var rows = scope.Database.Page<FormSubmission>(1, 100, new Sql("SELECT * FROM formSubmission ORDER BY Id DESC")).Items;

        return Ok(rows.Select(row => new SentForm(
            row.FormName,
            DateTime.SpecifyKind(row.SentAt, DateTimeKind.Utc),
            JsonSerializer.Deserialize<List<FormAnswer>>(row.Answers) ?? [])));
    }
}
