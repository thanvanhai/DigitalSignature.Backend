// ============================================
// 4. ISignatureProviderFactory.cs
// ============================================
using DigitalSignature.Domain.Interfaces;

namespace DigitalSignature.Application.Common.Interfaces;

public interface ISignatureProviderFactory
{
    ISignatureProvider GetProvider(string providerCode);
    ISignatureProvider GetDefaultProvider();
    IEnumerable<ISignatureProvider> GetAllProviders();
}