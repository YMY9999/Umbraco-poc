using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using POC.Models;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Infrastructure.Scoping;
using Umbraco.Cms.Web.Common.Filters;
using Umbraco.Cms.Web.Common.PublishedModels;
using Umbraco.Cms.Web.Website.Controllers;

namespace POC.Controllers;

// Runs when a visitor clicks the button on a form page.
public class FormSubmitController(
    IUmbracoContextAccessor umbracoContextAccessor,
    IUmbracoDatabaseFactory databaseFactory,
    ServiceContext services,
    AppCaches appCaches,
    IProfilingLogger profilingLogger,
    IPublishedUrlProvider publishedUrlProvider,
    IScopeProvider scopeProvider)
    : SurfaceController(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger, publishedUrlProvider)
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ValidateUmbracoFormRouteString]
    public IActionResult Submit()
    {
        if (CurrentPage is not FormPage page) { return NotFound(); }

        var answers = new List<FormAnswer>();

        // Go through the editor's fields, not through what the browser sent.
        foreach (var field in page.GetFields())
        {
            var name = field.Key.ToString();
            var value = Request.Form[name].ToString().Trim();

            var error = field.GetError(value);
            if (error is not null) { ModelState.AddModelError(name, error); }

            answers.Add(new FormAnswer(field.Label ?? "", value));
        }

        // Something is wrong: show the same page again with the errors.
        if (!ModelState.IsValid) { return CurrentUmbracoPage(); }

        Save(page, answers);

        // Redirect, so refreshing the page does not send the form twice.
        TempData["FormSent"] = true;
        return RedirectToCurrentUmbracoUrl();
    }

    private void Save(FormPage page, List<FormAnswer> answers)
    {
        using var scope = scopeProvider.CreateScope();

        scope.Database.Insert(new FormSubmission
        {
            FormName = page.Name,
            SentAt = DateTime.UtcNow,
            Answers = JsonSerializer.Serialize(answers)
        });

        scope.Complete();
    }
}
