namespace RentGuard.Shared.Wrappers;

/// <summary>
/// Standardized API response wrapper for all endpoints.
/// Ensures consistent response shape across the entire API surface.
/// </summary>
public class ApiResponse<T>
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = [];
    public T? Data { get; set; }
    public int StatusCode { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? TraceId { get; set; }

    public static ApiResponse<T> Success(T data, string message = "Operation completed successfully.", int statusCode = 200) =>
        new()
        {
            Succeeded = true,
            Data = data,
            Message = message,
            StatusCode = statusCode
        };

    public static ApiResponse<T> Fail(string message, int statusCode = 400, List<string>? errors = null) =>
        new()
        {
            Succeeded = false,
            Message = message,
            StatusCode = statusCode,
            Errors = errors ?? []
        };

    public static ApiResponse<T> Fail(List<string> errors, int statusCode = 400) =>
        new()
        {
            Succeeded = false,
            Message = "One or more validation errors occurred.",
            StatusCode = statusCode,
            Errors = errors
        };
}

/// <summary>
/// Non-generic version for responses without data payload.
/// </summary>
public class ApiResponse : ApiResponse<object>
{
    public static ApiResponse SuccessNoData(string message = "Operation completed successfully.", int statusCode = 200) =>
        new()
        {
            Succeeded = true,
            Message = message,
            StatusCode = statusCode
        };
}
