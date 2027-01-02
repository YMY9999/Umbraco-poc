using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Umbraco.Cms.Web.Common.PublishedModels;

namespace POC.Models;

public static class FormFieldExtensions
{
    public const int MaxLength = 1000;

    // The fields the editor added to this form.
    public static IEnumerable<FormField> GetFields(this FormPage page) =>
        page.FormFields?.Select(block => block.Content).OfType<FormField>() ?? [];

    // The dropdown choices: one on each line of the Options box.
    public static string[] GetOptions(this FormField field) =>
        (field.Options ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    // Returns the dictionary key of the error message, or null when the answer is fine.
    public static string? GetError(this FormField field, string value)
    {
        if (value == "") { return field.Required ? "FieldRequired" : null; }

        var isValid = value.Length <= MaxLength && field.FieldType switch
        {
            "Email" => new EmailAddressAttribute().IsValid(value),
            "Phone" => new PhoneAttribute().IsValid(value),
            "Number" => decimal.TryParse(value, CultureInfo.InvariantCulture, out _),
            "Date" => DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _),
            "Dropdown" => field.GetOptions().Contains(value),
            _ => true
        };

        return isValid ? null : "FieldInvalid";
    }
}
