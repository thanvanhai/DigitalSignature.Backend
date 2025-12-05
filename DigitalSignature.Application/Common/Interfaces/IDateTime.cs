// ============================================
// 4. IDateTime.cs
// Service để mock DateTime trong testing
// ============================================
namespace DigitalSignature.Application.Common.Interfaces;

public interface IDateTime
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}