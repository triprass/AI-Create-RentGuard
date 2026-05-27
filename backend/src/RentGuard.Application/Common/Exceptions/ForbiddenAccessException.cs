namespace RentGuard.Application.Common.Exceptions;

/// <summary>
/// Thrown when a user attempts an unauthorized action.
/// Maps to HTTP 403.
/// </summary>
public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException()
        : base("You do not have permission to perform this action.") { }

    public ForbiddenAccessException(string message)
        : base(message) { }
}
