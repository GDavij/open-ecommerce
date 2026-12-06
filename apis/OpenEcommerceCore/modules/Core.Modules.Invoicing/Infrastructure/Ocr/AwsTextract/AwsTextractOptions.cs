namespace Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract;

public sealed class AwsTextractOptions
{
    public const string SectionName = "AWS:Textract";

    public bool Enabled { get; set; } = false;

    public string Region { get; set; } = "sa-east-1";

    public string? BucketName { get; set; }
}
