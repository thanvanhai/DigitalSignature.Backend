// ============================================
// 5. SignatureProviderRepository.cs
// ============================================
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.Interfaces.Repositories;
using DigitalSignature.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalSignature.Infrastructure.Repositories;

public class SignatureProviderRepository : GenericRepository<SignatureProvider>, ISignatureProviderRepository
{
    public SignatureProviderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<SignatureProvider?> GetByCodeAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(sp => sp.Code == code, cancellationToken);
    }

    public async Task<SignatureProvider?> GetDefaultProviderAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(sp => sp.IsDefault && sp.IsActive, cancellationToken);
    }

    public async Task<List<SignatureProvider>> GetActiveProvidersAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(sp => sp.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<SignatureProvider>> GetProvidersByTypeAsync(
        ProviderType type,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(sp => sp.Type == type && sp.IsActive)
            .ToListAsync(cancellationToken);
    }
}