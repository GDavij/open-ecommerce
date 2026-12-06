namespace Core.Modules.Shared.Storage;

/// <summary>
/// Cloud-agnostic object/blob storage abstraction supporting AWS S3, Azure Blob Storage, and in-memory test mocks.
/// </summary>
public interface IBlobStorageService
{
    /// <summary>
    /// Uploads content stream to the specified bucket or container.
    /// </summary>
    Task<string> UploadAsync(string containerOrBucket, string blobName, Stream content, string contentType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads blob stream from the specified bucket or container.
    /// </summary>
    Task<Stream?> DownloadAsync(string containerOrBucket, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a blob from the specified bucket or container.
    /// </summary>
    Task<bool> DeleteAsync(string containerOrBucket, string blobName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Computes the public or pre-signed URL for accessing the blob.
    /// </summary>
    Task<string> GetBlobUrlAsync(string containerOrBucket, string blobName, CancellationToken cancellationToken = default);
}
