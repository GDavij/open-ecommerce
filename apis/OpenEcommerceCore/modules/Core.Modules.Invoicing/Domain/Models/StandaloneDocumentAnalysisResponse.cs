using System;

namespace Core.Modules.Invoicing.Domain.Models;

public record StandaloneDocumentAnalysisResponse(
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
