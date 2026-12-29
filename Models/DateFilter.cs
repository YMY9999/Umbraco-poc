using System.Globalization;

namespace POC.Models;

public class DateFilter
{
    public DateFilter(string? from, string? to)
    {
        From = Parse(from);
        To = Parse(to);
    }

    public DateOnly? From { get; }
    public DateOnly? To { get; }
    public bool IsActive => From is not null || To is not null;

    public bool Matches(DateTime date)
    {
        var day = DateOnly.FromDateTime(date);
        return (From is null || day >= From) && (To is null || day <= To);
    }

    // Date boxes in the browser always send year-month-day, in every language.
    private static DateOnly? Parse(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
}
