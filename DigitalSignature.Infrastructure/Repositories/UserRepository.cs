// Infrastructure/Repositories/UserRepository.cs
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Interfaces.Repositories;
using DigitalSignature.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalSignature.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByIdWithCertificatesAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.Certificates)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }

    public async Task<bool> IsEmailExistsAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(u => u.Email == email, cancellationToken);
    }

    /// <summary>
    /// Lấy users theo role name
    /// </summary>
    public async Task<List<User>> GetUsersByRoleAsync(
        string roleName,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)  // ✅ Include Role entity
            .Where(u => u.UserRoles.Any(ur => ur.Role.Name == roleName))  // ✅ Query qua UserRoles
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Lấy user với roles
    /// </summary>
    public async Task<User?> GetByIdWithRolesAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    /// <summary>
    /// Lấy user với full details
    /// </summary>
    public async Task<User?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.Certificates)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
}