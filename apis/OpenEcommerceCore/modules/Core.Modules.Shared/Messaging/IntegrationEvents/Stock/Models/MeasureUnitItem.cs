using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

public record MeasureUnitItem
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string? ShortName { get; init; }
    public string Symbol { get; init; } = default!;
    
    private MeasureUnitItem()
    {}

    public static MeasureUnitItem Create(
        Guid id,
        string name,
        string? shortName,
        string symbol)
    {
        return new MeasureUnitItem
        {
            Id = id,
            Name = name,
            ShortName = shortName,
            Symbol = symbol
        };
    }
}
