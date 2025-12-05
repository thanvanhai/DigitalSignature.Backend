// ============================================
// 2. IFileStorageService.cs
// ============================================
using Microsoft.AspNetCore.Http;

namespace DigitalSignature.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadAsync(IFormFile file, string fileName, CancellationToken cancellationToken = default);
    Task<string> UploadAsync(byte[] fileBytes, string fileName, CancellationToken cancellationToken = default);
    Task<byte[]> DownloadAsync(string filePath, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string filePath, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string filePath, CancellationToken cancellationToken = default);
    Task<string> GetDownloadUrlAsync(string filePath, int expiryMinutes = 60, CancellationToken cancellationToken = default);
}