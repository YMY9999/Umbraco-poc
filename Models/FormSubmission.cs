using NPoco;
using Umbraco.Cms.Infrastructure.Persistence.DatabaseAnnotations;

namespace POC.Models;

// One question and what the visitor answered.
public record FormAnswer(string Label, string Value);

// One row in the database: a form that a visitor sent.
[TableName("formSubmission")]
[PrimaryKey("Id", AutoIncrement = true)]
public class FormSubmission
{
    [PrimaryKeyColumn(AutoIncrement = true)]
    public int Id { get; set; }

    public string FormName { get; set; } = "";

    public DateTime SentAt { get; set; }

    // All the answers as JSON, because every form has different fields.
    [SpecialDbType(SpecialDbTypes.NVARCHARMAX)]
    public string Answers { get; set; } = "";
}
