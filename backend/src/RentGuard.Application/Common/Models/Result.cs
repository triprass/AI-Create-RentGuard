namespace RentGuard.Application.Common.Models;

public class Result
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public IReadOnlyList<string> Errors { get; init; } = [];

    public static Result Success(string message = "Success") => new() { IsSuccess = true, Message = message };
    public static Result Failure(params string[] errors) => new() { IsSuccess = false, Message = "Failure", Errors = errors };
}

public class Result<T> : Result
{
    public T? Data { get; init; }

    public static Result<T> Success(T data, string message = "Success") => new() { IsSuccess = true, Data = data, Message = message };
    public new static Result<T> Failure(params string[] errors) => new() { IsSuccess = false, Message = "Failure", Errors = errors };
}
