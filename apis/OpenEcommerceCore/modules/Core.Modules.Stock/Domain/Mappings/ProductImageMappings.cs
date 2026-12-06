using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;
using Core.Modules.Stock.Domain.Entities.Product;

namespace Core.Modules.Stock.Domain.Mappings;

internal static class ProductImageMappings
{
    public static ProductImageItem MapToProductImageItem(this ProductImage image)
    {
        return ProductImageItem.Create(
            id: image.Id,
            productId: image.Product.Id,
            description: image.Description,
            url: image.Url);
    }
}
