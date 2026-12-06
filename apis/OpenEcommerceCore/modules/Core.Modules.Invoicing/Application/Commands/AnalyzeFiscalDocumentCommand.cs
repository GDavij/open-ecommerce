namespace Core.Modules.Invoicing.Application.Commands;

/// <summary>
/// Command to perform standalone AI document extraction and verification without linking to a pre-existing invoice.
/// </summary>
public record AnalyzeFiscalDocumentCommand(
    string DocumentContent,
    string? ProviderName);
