using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentGuard.Shared.Constants;
using RentGuard.Shared.Wrappers;

namespace RentGuard.API.Controllers;

/// <summary>
/// Health check and API info endpoint.
/// </summary>
[AllowAnonymous]
public class HealthController : BaseApiController
{
    /// <summary>
    /// Returns API status and version information.
    /// </summary>
    [HttpGet("ping")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public IActionResult Ping()
    {
        var info = new
        {
            Application = AppConstants.App.Name,
            Version = AppConstants.App.Version,
            Description = AppConstants.App.Description,
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"
        };

        return Ok(info, "RentGuard Finance API is running.");
    }
}
