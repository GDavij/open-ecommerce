using System;

namespace Core.Modules.Invoicing.Domain.Models;

public record SimulatedFiscalInvoiceResponse(
    Guid SimulationId,
    string AccessKey,
    string SefazMockProtocol,
    int Series,
    long InvoiceNumber,
    string OriginState,
    string DestinationState,
    string CustomerTaxId,
    string CustomerName,
    decimal TotalAmount,
    decimal TotalTaxAmount,
    TaxBreakdownResponse TaxBreakdown,
    MlFiscalValidationResult MlValidation,
    DateTime SimulatedAt,
    string XmlDigest);
