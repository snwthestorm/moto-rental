using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MotoRental.Domain.Interfaces;

namespace MotoRental.Infrastructure.Storage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _storagePath;
    private readonly ILogger<LocalFileStorageService> _logger;

    public LocalFileStorageService(IConfiguration configuration, ILogger<LocalFileStorageService> logger)
    {
        _logger = logger;
        _storagePath = configuration["Storage:LocalPath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "storage", "cnh-images");

        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
            _logger.LogInformation("Created storage directory: {StoragePath}", _storagePath);
        }
    }

    public async Task<string> UploadAsync(byte[] fileData, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var filePath = Path.Combine(_storagePath, fileName);

        await File.WriteAllBytesAsync(filePath, fileData, cancellationToken);

        _logger.LogInformation("File uploaded successfully: {FilePath} ({Size} bytes)", filePath, fileData.Length);
        return filePath;
    }

    public async Task<byte[]?> DownloadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
        {
            _logger.LogWarning("File not found: {FilePath}", filePath);
            return null;
        }

        return await File.ReadAllBytesAsync(filePath, cancellationToken);
    }

    public Task DeleteAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            _logger.LogInformation("File deleted: {FilePath}", filePath);
        }

        return Task.CompletedTask;
    }
}