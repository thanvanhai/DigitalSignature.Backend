// ============================================
// 5. IUserCertificateRepository.cs
// ============================================
using DigitalSignature.Domain.Entities;

namespace DigitalSignature.Domain.Interfaces.Repositories;

public interface IUserCertificateRepository : IGenericRepository<UserCertificate>
{
    /// <summary>
    /// Lấy certificates của user
    /// </summary>
    Task<List<UserCertificate>> GetUserCertificatesAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy active certificates của user
    /// </summary>
    Task<List<UserCertificate>> GetActiveUserCertificatesAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tìm certificate theo serial number
    /// </summary>
    Task<UserCertificate?> GetBySerialNumberAsync(
        string serialNumber,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy certificates sắp hết hạn (trong X ngày)
    /// </summary>
    Task<List<UserCertificate>> GetExpiringCertificatesAsync(
        int daysBeforeExpiry,
        CancellationToken cancellationToken = default);
}
