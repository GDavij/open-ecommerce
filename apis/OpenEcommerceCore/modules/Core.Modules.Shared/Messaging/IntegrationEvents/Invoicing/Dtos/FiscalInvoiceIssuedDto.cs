using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Dtos;

/// <summary>
/// Data transfer object carrying issued fiscal invoice data.
/// </summary>
public record FiscalInvoiceIssuedDto
{
    public Guid InvoiceId { get; init; }
    public Guid OrderId { get; init; }
    public string AccessKey { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public decimal TotalTaxAmount { get; init; }
    public string DestinationState { get; init; } = string.Empty;
    public DateTime IssuedAt { get; init; }
}
