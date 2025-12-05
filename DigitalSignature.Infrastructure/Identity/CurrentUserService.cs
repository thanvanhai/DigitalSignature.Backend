// Infrastructure/Identity/CurrentUserService.cs
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using DigitalSignature.Application.Common.Interfaces;

namespace DigitalSignature.Infrastructure.Identity;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// User ID - throws exception if not authenticated
    /// </summary>
    public Guid UserId
    {
        get
        {
            var userId = UserIdOrNull;

            if (!userId.HasValue)
            {
                throw new UnauthorizedAccessException("User is not authenticated");
            }

            return userId.Value;
        }
    }

    /// <summary>
    /// User ID or null if not authenticated
    /// </summary>
    public Guid? UserIdOrNull
    {
        get
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
        }
    }

    public string? Username =>
        _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name);

    public string? Email =>
        _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);

    public string? IpAddress =>
        _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}