// ============================================
// ISignatureProviderFactory.cs
// Path: Domain/Interfaces/ISignatureProviderFactory.cs
// Factory pattern for managing multiple providers
// ============================================

using DigitalSignature.Domain.Interfaces;

/// <summary>
/// Factory to get signature providers
/// </summary>
public interface ISignatureProviderFactory
{
    ISignatureProvider GetProvider(string providerCode);
    ISignatureProvider GetDefaultProvider();
    IEnumerable<ISignatureProvider> GetAllProviders();
}