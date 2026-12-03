using System.Collections.Concurrent;

namespace Core.Modules.Shared.Storage;

/// <summary>
/// Thread-safe in-memory blob storage provider for tests and zero-dependency local verification.
/// </summary>
public sealed class InMemoryBlobStorageService : IBlobStorageService
{
    private readonly ConcurrentDictionary<string, byte[]> _storage = new();
    private readonly string _baseUrl;

    public InMemoryBlobStorageService(string baseUrl = "https://mock-storage.openecommerce.internal")
    {
        _baseUrl = baseUrl.TrimEnd('/');
    }

    public async Task<string> UploadAsync(string containerOrBucket, string blobName, Stream content, string contentType, CancellationToken cancellationToken = default)
    {
        using var memoryStream = new MemoryStream();
        await content.CopyToAsync(memoryStream, cancellationToken);
        var key = BuildKey(containerOrBucket, blobName);
        _storage[key] = memoryStream.ToArray();
        return $"{_baseUrl}/{containerOrBucket}/{blobName}";
    }

    public Task<Stream?> DownloadAsync(string containerOrBucket, string blobName, CancellationToken cancellationToken = default)
    {
        var key = BuildKey(containerOrBucket, blobName);
        if (_storage.TryGetValue(key, out var bytes))
        {
            Stream stream = new MemoryStream(bytes);
            return Task.FromResult<Stream?>(stream);
        }

        return Task.FromResult<Stream?>(null);
    }

    public Task<bool> DeleteAsync(string containerOrBucket, string blobName, CancellationToken cancellationToken = default)
    {
        var key = BuildKey(containerOrBucket, blobName);
        var removed = _storage.TryRemove(key, out _);
        return Task.FromResult(removed);
    }

    public Task<string> GetBlobUrlAsync(string containerOrBucket, string blobName, CancellationToken cancellationToken = default)
    {
        return Task.FromResult($"{_baseUrl}/{containerOrBucket}/{blobName}");
    }

    private static string BuildKey(string container, string blob) => $"{container.ToLowerInvariant()}::{blob}";
}
