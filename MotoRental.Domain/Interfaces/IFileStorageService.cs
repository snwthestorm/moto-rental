namespace MotoRental.Domain.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadAsync(byte[] fileData, string fileName, string contentType, CancellationToken ct = default);
    Task<byte[]?> DownloadAsync(string filePath, CancellationToken ct = default);
    Task DeleteAsync(string filePath, CancellationToken ct = default);
}