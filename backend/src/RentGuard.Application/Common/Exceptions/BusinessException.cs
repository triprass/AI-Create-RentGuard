namespace RentGuard.Application.Common.Exceptions;

/// <summary>
/// Thrown when a business rule is violated.
/// Maps to HTTP 422 Unprocessable Entity.
/// </summary>
public class BusinessException : Exception
{
    public string Code { get; }

    public BusinessException(string message, string code = "BUSINESS_RULE_VIOLATION")
        : base(message)
    {
        Code = code;
    }
}
