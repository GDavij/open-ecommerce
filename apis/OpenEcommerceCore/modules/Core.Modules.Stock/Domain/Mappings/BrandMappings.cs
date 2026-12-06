using System.Linq;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;
using Core.Modules.Stock.Domain.Entities;

namespace Core.Modules.Stock.Domain.Mappings;

internal static class BrandMappings
{
    public static BrandItem MapToBrandItem(this Brand brand)
    {
        return BrandItem.Create(
            brand.Id,
            brand.Name,
            brand.Description ?? string.Empty,
            brand.Products.Select(p => p.Id).ToList());
    }
}
