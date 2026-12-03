using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.Product;

public class AddedImageToProductIntegrationEvent
{
    public ProductImageItem ProductImage { get; init; } = default!;

    private AddedImageToProductIntegrationEvent()
    {}

    public static AddedImageToProductIntegrationEvent CreateEvent(ProductImageItem productImage)
    {
        return new AddedImageToProductIntegrationEvent
        {
            ProductImage = productImage
        };
    }
}
