using System;
using System.Collections.Generic;

namespace Core.Modules.Invoicing.Domain.Models;

public record ExtractedFiscalDocument(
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
    IReadOnlyDictionary<string, string> RawMetadata);
