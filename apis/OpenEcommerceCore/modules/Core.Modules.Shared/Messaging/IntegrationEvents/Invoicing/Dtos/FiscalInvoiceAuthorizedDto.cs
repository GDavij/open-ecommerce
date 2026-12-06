using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Dtos;

/// <summary>
/// Data transfer object carrying authorized fiscal invoice data.
/// </summary>
public record FiscalInvoiceAuthorizedDto
{
    public Guid InvoiceId { get; init; }
    public Guid OrderId { get; init; }
    public string AccessKey { get; init; } = string.Empty;
    public string SefazProtocol { get; init; } = string.Empty;
    public DateTime AuthorizedAt { get; init; }
}
