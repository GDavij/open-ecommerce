using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Events.MeasureUnit;

public class MeasureUnitUpdatedIntegrationEvent
{
    public MeasureUnitItem MeasureUnit { get; init; } = default!;

    private MeasureUnitUpdatedIntegrationEvent()
    {}

    public static MeasureUnitUpdatedIntegrationEvent CreateEvent(MeasureUnitItem measureUnit)
    {
        return new MeasureUnitUpdatedIntegrationEvent
        {
            MeasureUnit = measureUnit
        };
    }
}
