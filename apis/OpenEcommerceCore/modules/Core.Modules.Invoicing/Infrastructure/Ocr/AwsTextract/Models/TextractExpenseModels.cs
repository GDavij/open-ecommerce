using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Core.Modules.Invoicing.Infrastructure.Ocr.AwsTextract.Models;

public sealed class TextractExpenseResponse
{
    [JsonPropertyName("DocumentMetadata")]
    public TextractDocumentMetadata? DocumentMetadata { get; set; }

    [JsonPropertyName("ExpenseDocuments")]
    public List<TextractExpenseDocument> ExpenseDocuments { get; set; } = [];
}

public sealed class TextractDocumentMetadata
{
    [JsonPropertyName("Pages")]
    public int Pages { get; set; }
}

public sealed class TextractExpenseDocument
{
    [JsonPropertyName("ExpenseIndex")]
    public int ExpenseIndex { get; set; }

    [JsonPropertyName("SummaryFields")]
    public List<TextractExpenseField> SummaryFields { get; set; } = [];

    [JsonPropertyName("LineItemGroups")]
    public List<TextractLineItemGroup> LineItemGroups { get; set; } = [];

    [JsonPropertyName("Blocks")]
    public List<TextractBlock>? Blocks { get; set; }
}

public sealed class TextractExpenseField
{
    [JsonPropertyName("Type")]
    public TextractExpenseType? Type { get; set; }

    [JsonPropertyName("LabelDetection")]
    public TextractDetection? LabelDetection { get; set; }

    [JsonPropertyName("ValueDetection")]
    public TextractDetection? ValueDetection { get; set; }

    [JsonPropertyName("PageNumber")]
    public int PageNumber { get; set; }
}

public sealed class TextractExpenseType
{
    [JsonPropertyName("Text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("Confidence")]
    public decimal Confidence { get; set; }
}

public sealed class TextractDetection
{
    [JsonPropertyName("Text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("Confidence")]
    public decimal Confidence { get; set; }

    [JsonPropertyName("Geometry")]
    public TextractGeometry? Geometry { get; set; }
}

public sealed class TextractLineItemGroup
{
    [JsonPropertyName("LineItemGroupIndex")]
    public int LineItemGroupIndex { get; set; }

    [JsonPropertyName("LineItems")]
    public List<TextractLineItem> LineItems { get; set; } = [];
}

public sealed class TextractLineItem
{
    [JsonPropertyName("LineItemExpenseFields")]
    public List<TextractExpenseField> LineItemExpenseFields { get; set; } = [];
}
