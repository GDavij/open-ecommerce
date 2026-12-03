using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract.Models;

public sealed class TextractBlockResponse
{
    [JsonPropertyName("DocumentMetadata")]
    public TextractDocumentMetadata? DocumentMetadata { get; set; }

    [JsonPropertyName("Blocks")]
    public List<TextractBlock> Blocks { get; set; } = [];
}

public sealed class TextractBlock
{
    [JsonPropertyName("BlockType")]
    public string BlockType { get; set; } = string.Empty;

    [JsonPropertyName("Id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("Text")]
    public string? Text { get; set; }

    [JsonPropertyName("Confidence")]
    public decimal Confidence { get; set; }

    [JsonPropertyName("EntityTypes")]
    public List<string>? EntityTypes { get; set; }

    [JsonPropertyName("Relationships")]
    public List<TextractRelationship>? Relationships { get; set; }

    [JsonPropertyName("Geometry")]
    public TextractGeometry? Geometry { get; set; }
}

public sealed class TextractRelationship
{
    [JsonPropertyName("Type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("Ids")]
    public List<string> Ids { get; set; } = [];
}

public sealed class TextractGeometry
{
    [JsonPropertyName("BoundingBox")]
    public TextractBoundingBox? BoundingBox { get; set; }
}

public sealed class TextractBoundingBox
{
    [JsonPropertyName("Width")]
    public decimal Width { get; set; }

    [JsonPropertyName("Height")]
    public decimal Height { get; set; }

    [JsonPropertyName("Left")]
    public decimal Left { get; set; }

    [JsonPropertyName("Top")]
    public decimal Top { get; set; }
}
