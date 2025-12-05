// ============================================
// 1. LocalFileStorageService.cs
// Path: Infrastructure/FileStorage/LocalFileStorageService.cs
// Implementation for local file storage
// ============================================
using DigitalSignature.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace DigitalSignature.Infrastructure.FileStorage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _storagePath;

    public LocalFileStorageService(IConfiguration configuration)
    {
        _storagePath = configuration["FileStorage:LocalPath"] ?? "uploads";

        // Create directory if not exists
        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    public async Task<string> UploadAsync(
        IFormFile file,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var filePath = Path.Combine(_storagePath, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        return filePath;
    }

    public async Task<string> UploadAsync(
        byte[] fileBytes,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var filePath = Path.Combine(_storagePath, fileName);

        await File.WriteAllBytesAsync(filePath, fileBytes, cancellationToken);

        return filePath;
    }

    public async Task<byte[]> DownloadAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        return await File.ReadAllBytesAsync(filePath, cancellationToken);
    }

    public Task<bool> DeleteAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    public Task<bool> ExistsAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(File.Exists(filePath));
    }

    public Task<string> GetDownloadUrlAsync(
        string filePath,
        int expiryMinutes = 60,
        CancellationToken cancellationToken = default)
    {
        // For local storage, just return the file path
        // In production, you might want to generate a temporary URL
        return Task.FromResult(filePath);
    }
}