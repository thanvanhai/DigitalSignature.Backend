using DigitalSignature.Domain.Interfaces;

namespace DigitalSignature.Infrastructure.SignatureProviders;

public class SignatureProviderFactory : ISignatureProviderFactory
{
    private readonly IEnumerable<ISignatureProvider> _providers;

    public SignatureProviderFactory(IEnumerable<ISignatureProvider> providers)
    {
        _providers = providers;
    }

    public ISignatureProvider GetProvider(string providerCode)
    {
        var provider = _providers.FirstOrDefault(p =>
            p.ProviderCode.Equals(providerCode, StringComparison.OrdinalIgnoreCase));

        return provider ?? throw new InvalidOperationException(
            $"Provider '{providerCode}' not found");
    }

    public ISignatureProvider GetDefaultProvider()
    {
        return _providers.First(); // Or get from configuration
    }

    public IEnumerable<ISignatureProvider> GetAllProviders()
    {
        return _providers;
    }
}