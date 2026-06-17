using AttendanceSystem.Application.DTOs;
using AttendanceSystem.Application.Features;
using AttendanceSystem.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace AttendanceSystem.Presentation.Controllers;

/// <summary>
/// Authentication endpoints.
/// </summary>
[Tags("Auth")]
public sealed class AuthController(ISender sender) : BaseApiController(sender)
{
    /// <summary>POST /api/v1/auth/login</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new LoginCommand(request), cancellationToken));

    /// <summary>POST /api/v1/auth/register</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new RegisterCommand(request), cancellationToken));

    /// <summary>POST /api/v1/auth/refresh-token</summary>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request, CancellationToken cancellationToken)
        => Ok(await Sender.Send(new RefreshTokenCommand(request), cancellationToken));

    /// <summary>POST /api/v1/auth/logout</summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var userId)) throw new DomainException("Invalid user context");
        return Ok(await Sender.Send(new LogoutCommand(userId), cancellationToken));
    }
}
