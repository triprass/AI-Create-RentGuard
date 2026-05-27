using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RentGuard.Shared.Wrappers;

namespace RentGuard.API.Controllers;

/// <summary>
/// Base controller for all API endpoints.
/// Provides MediatR access and standardized response helpers.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    private ISender? _mediator;

    protected ISender Mediator =>
        _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    protected IActionResult Ok<T>(T data, string message = "Operation completed successfully.") =>
        base.Ok(ApiResponse<T>.Success(data, message));

    protected IActionResult Created<T>(T data, string message = "Resource created successfully.") =>
        StatusCode(201, ApiResponse<T>.Success(data, message, 201));

    protected IActionResult NoContent(string message = "Operation completed successfully.") =>
        base.Ok(ApiResponse.SuccessNoData(message));

    protected IActionResult BadRequest(string message, List<string>? errors = null) =>
        base.BadRequest(ApiResponse<object>.Fail(message, 400, errors));

    protected IActionResult NotFound(string message) =>
        base.NotFound(ApiResponse<object>.Fail(message, 404));

    protected IActionResult Forbidden(string message) =>
        StatusCode(403, ApiResponse<object>.Fail(message, 403));

    protected IActionResult Paged<T>(PagedResponse<T> pagedResponse) =>
        base.Ok(pagedResponse);
}
