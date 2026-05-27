namespace RentGuard.Application.Common.Interfaces;

/// <summary>
/// Email service abstraction for notification delivery.
/// </summary>
public interface IEmailService
{
    Task SendAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default);
    Task SendTemplateAsync(string to, string templateName, object model, CancellationToken cancellationToken = default);
}
