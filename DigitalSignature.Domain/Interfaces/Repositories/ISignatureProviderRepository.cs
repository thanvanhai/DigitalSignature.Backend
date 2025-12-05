// ============================================
// 7. ISignatureProviderRepository.cs
// ============================================
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;

namespace DigitalSignature.Domain.Interfaces.Repositories;

public interface ISignatureProviderRepository : IGenericRepository<SignatureProvider>
{
    /// <summary>
    /// Lấy provider theo code
    /// </summary>
    Task<SignatureProvider?> GetByCodeAsync(
        string code,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy default provider
    /// </summary>
    Task<SignatureProvider?> GetDefaultProviderAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy active providers
    /// </summary>
    Task<List<SignatureProvider>> GetActiveProvidersAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy providers theo type
    /// </summary>
    Task<List<SignatureProvider>> GetProvidersByTypeAsync(
        ProviderType type,
        CancellationToken cancellationToken = default);
}