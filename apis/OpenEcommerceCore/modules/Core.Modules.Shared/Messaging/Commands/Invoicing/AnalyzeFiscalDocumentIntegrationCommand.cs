namespace Core.Modules.Shared.Messaging.Commands.Invoicing;

public record AnalyzeFiscalDocumentIntegrationCommand(
    string DocumentContent,
    string? ProviderName = "AwsTextract");

public record AnalyzeFiscalDocumentIntegrationResponse(
    string AccessKey,
    string IssuerTaxId,
    string RecipientTaxId,
    decimal TotalAmount,
    decimal IcmsAmount,
    decimal PisAmount,
    decimal CofinsAmount,
    decimal TotalTaxAmount,
    decimal ConfidenceScore,
    string DocumentType,
    string Provider,
    bool IsAccessKeyChecksumValid,
    string ValidationMessage);
