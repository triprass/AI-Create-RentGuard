using RentGuard.Shared.Constants;

namespace RentGuard.Application.Common.Models;

/// <summary>
/// Base pagination parameters for list queries.
/// </summary>
public record PaginationQuery(
    int PageNumber = AppConstants.Pagination.DefaultPageNumber,
    int PageSize = AppConstants.Pagination.DefaultPageSize,
    string? SearchTerm = null,
    string? SortBy = null,
    bool SortDescending = false
)
{
    public int ValidatedPageSize =>
        Math.Min(Math.Max(1, PageSize), AppConstants.Pagination.MaxPageSize);

    public int ValidatedPageNumber =>
        Math.Max(1, PageNumber);
}
