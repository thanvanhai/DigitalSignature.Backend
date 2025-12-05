// API/Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace DigitalSignature.API.Controllers;

/// <summary>
/// Authentication endpoints
/// </summary>
public class AuthController : BaseApiController
{
    /// <summary>
    /// Login endpoint
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        // TODO: Implement login command
        // var command = new LoginCommand(request.Email, request.Password);
        // var result = await Mediator.Send(command);

        return Success(new
        {
            Token = "sample-jwt-token",
            RefreshToken = "sample-refresh-token",
            ExpiresIn = 3600
        }, "Login successful");
    }

    /// <summary>
    /// Register new user
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        // TODO: Implement register command
        return Created(new { UserId = Guid.NewGuid() }, message: "User registered successfully");
    }

    /// <summary>
    /// Refresh access token
    /// </summary>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        // TODO: Implement refresh token command
        return Success(new
        {
            Token = "new-jwt-token",
            RefreshToken = "new-refresh-token",
            ExpiresIn = 3600
        });
    }

    /// <summary>
    /// Logout
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        // TODO: Implement logout command (revoke refresh token)
        return Success<object>(null, "Logout successful");
    }
}

// DTOs
public record LoginRequest(string Email, string Password);
public record RegisterRequest(string Username, string Email, string Password, string FullName, string? PhoneNumber);
public record RefreshTokenRequest(string RefreshToken);