
using ContactsSystemApplication.Interfaces;
using ContactsSystemApplication.Requests;
using ContactsSystemApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ContactsSystemApi.Controllers;

[Route("api/Auth")]
[ApiController]
public class AuthController(
    IAuthService authService,
    LoginRateLimitStatusStore loginRateLimitStatusStore) : ControllerBase
{
    [HttpGet("LoginRateLimitStatus")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetLoginRateLimitStatus()
    {
        Response.Headers.CacheControl = "no-store";

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            return Ok(new LoginRateLimitStatusResponse(false, 0));
        }

        var remaining = loginRateLimitStatusStore.GetRemaining(ipAddress);

        if (remaining is null)
        {
            return Ok(new LoginRateLimitStatusResponse(false, 0));
        }

        var seconds = Math.Max(
            1,
            (int)Math.Ceiling(remaining.Value.TotalSeconds));

        return Ok(new LoginRateLimitStatusResponse(true, seconds));
    }

    [EnableRateLimiting("RegisterPolicy")]
    [HttpPost("Register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterAsync(
            request,
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [EnableRateLimiting("LoginPolicy")]
    [HttpPost("Login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(
            request,
            cancellationToken);

        return Ok(result);
    }

    [EnableRateLimiting("RefreshPolicy")]
    [HttpPost("Refresh")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> RefreshAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.RefreshTokenAsync(
            request,
            cancellationToken);

        return Ok(result);
    }

    [EnableRateLimiting("LogoutPolicy")]
    [HttpPost("Logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> LogoutAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        await authService.LogoutAsync(
            request,
            cancellationToken);

        return NoContent();
    }
}

public sealed record LoginRateLimitStatusResponse(
    bool IsBlocked,
    int RetryAfterSeconds);
