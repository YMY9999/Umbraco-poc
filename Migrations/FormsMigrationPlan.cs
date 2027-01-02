using POC.Models;
using Umbraco.Cms.Core.Packaging;
using Umbraco.Cms.Infrastructure.Migrations;

namespace POC.Migrations;

// Umbraco finds this class by itself and runs each step once, when the site starts.
public class FormsMigrationPlan() : PackageMigrationPlan("POC Forms")
{
    protected override void DefinePlan() => To<CreateFormSubmissionTable>("create-form-submission-table");
}

public class CreateFormSubmissionTable(IMigrationContext context) : AsyncMigrationBase(context)
{
    protected override Task MigrateAsync()
    {
        if (!TableExists("formSubmission"))
        {
            Create.Table<FormSubmission>().Do();
        }

        return Task.CompletedTask;
    }
}
