// Application/Common/Interfaces/ICurrentUserService.cs
namespace DigitalSignature.Application.Common.Interfaces;

public interface ICurrentUserService
{
    /// <summary>
    /// User ID (throws exception if not authenticated)
    /// </summary>
    Guid UserId { get; }

    /// <summary>
    /// User ID or null if not authenticated
    /// </summary>
    Guid? UserIdOrNull { get; }

    string? Username { get; }
    string? Email { get; }
    string? IpAddress { get; }
    bool IsAuthenticated { get; }
}