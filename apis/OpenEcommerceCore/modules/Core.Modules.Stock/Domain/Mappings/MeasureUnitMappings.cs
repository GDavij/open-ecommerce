using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;
using Core.Modules.Stock.Domain.Entities;

namespace Core.Modules.Stock.Domain.Mappings;

internal static class MeasureUnitMappings
{
    public static MeasureUnitItem MapToMeasureUnitItem(this MeasureUnit measureUnit)
    {
        return MeasureUnitItem.Create(
            id: measureUnit.Id, 
            name: measureUnit.Name,
            shortName: measureUnit.ShortName,
            symbol: measureUnit.Symbol);
    }
}
