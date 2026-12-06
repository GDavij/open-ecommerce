namespace Core.Modules.Shared.Storage;

/// <summary>
/// Supported cloud object storage providers.
/// </summary>
public enum StorageProviderType
{
    /// <summary>
    /// In-memory storage mock for fast unit tests and zero-dependency offline runs.
    /// </summary>
    InMemory = 0,

    /// <summary>
    /// Azure Blob Storage / Azurite emulator.
    /// </summary>
    AzureBlob = 1,

    /// <summary>
    /// Amazon Simple Storage Service (AWS S3) or LocalStack S3.
    /// </summary>
    AwsS3 = 2
}
