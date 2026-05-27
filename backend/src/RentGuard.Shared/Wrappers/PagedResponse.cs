namespace RentGuard.Shared.Wrappers;

/// <summary>
/// Paginated response wrapper with metadata.
/// </summary>
public class PagedResponse<T> : ApiResponse<IReadOnlyList<T>>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public static PagedResponse<T> Create(
        IReadOnlyList<T> data,
        int pageNumber,
        int pageSize,
        int totalCount,
        string message = "Data retrieved successfully.") =>
        new()
        {
            Succeeded = true,
            Data = data,
            Message = message,
            StatusCode = 200,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
}
