namespace Core.Modules.Invoicing.Domain.Models;

public record ReceiverDeclaration(
    string ReceiverTaxId,
    string CustomerName,
    string DestinationState,
    string DestinationCity,
    string DestinationPostalCode,
    string DestinationAddress,
    bool IsFinalConsumer,
    bool IsTaxContributor);
