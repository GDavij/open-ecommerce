using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.MeasureUnit;

public class MeasureUnitCreatedIntegrationEvent
{
    public MeasureUnitItem MeasureUnit { get; init; } = default!;

    private MeasureUnitCreatedIntegrationEvent()
    {}

    public static MeasureUnitCreatedIntegrationEvent CreateEvent(MeasureUnitItem measureUnit)
    {
        return new MeasureUnitCreatedIntegrationEvent
        {
            MeasureUnit = measureUnit
        };
    }
}
