using System.Linq;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;
using Core.Modules.Stock.Domain.Entities.Product;

namespace Core.Modules.Stock.Domain.Mappings;

internal static class ProductTagMappings
{
    public static ProductTagItem MapToProductTagItem(this ProductTag productTag)
    {
        return ProductTagItem.Create(
            productTag.Id,
            productTag.Name,
            productTag.TaggedProducts.Select(p => p.Id).ToList());
    }
}
