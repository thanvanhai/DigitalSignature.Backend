// ============================================
// 4. IUserRepository.cs
// ============================================
using DigitalSignature.Domain.Entities;

namespace DigitalSignature.Domain.Interfaces.Repositories;

public interface IUserRepository : IGenericRepository<User>
{
    /// <summary>
    /// Lấy user kèm certificates
    /// </summary>
    Task<User?> GetByIdWithCertificatesAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tìm user theo email
    /// </summary>
    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tìm user theo username
    /// </summary>
    Task<User?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Kiểm tra email đã tồn tại
    /// </summary>
    Task<bool> IsEmailExistsAsync(
        string email,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy users theo role
    /// </summary>
    Task<List<User>> GetUsersByRoleAsync(
        string role,
        CancellationToken cancellationToken = default);
}