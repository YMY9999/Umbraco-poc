namespace POC.Models;

public class Pager
{
    public const string QueryKey = "page";
    private const int DefaultPageSize = 10;

    public Pager(string? requestedPage, int itemsPerPage, long totalItems)
    {
        PageSize = itemsPerPage > 0 ? itemsPerPage : DefaultPageSize;
        TotalItems = (int)totalItems;
        TotalPages = Math.Max(1, (int)Math.Ceiling(TotalItems / (double)PageSize));

        // Anything that isn't a valid page number falls back to the nearest real page.
        _ = int.TryParse(requestedPage, out var page);
        CurrentPage = Math.Clamp(page, 1, TotalPages);
    }

    public int PageSize { get; }
    public int TotalItems { get; }
    public int TotalPages { get; }
    public int CurrentPage { get; }
    public int Skip => (CurrentPage - 1) * PageSize;
}
