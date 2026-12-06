using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

public record ProductDetailItem
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public int ShowOrder { get; init; }
    public string Name { get; init; } = default!;
    public string Value { get; init; } = default!;
    public MeasureUnitItem? MeasureUnit { get; init; }
    
    private ProductDetailItem()
    {}

    public static ProductDetailItem Create(
        Guid id,
        Guid productId,
        int showOrder,
        string name,
        string value,
        MeasureUnitItem? measureUnit)
    {
        return new ProductDetailItem
        {
            Id = id,
            ProductId = productId,
            ShowOrder = showOrder,
            Name = name,
            Value = value,
            MeasureUnit = measureUnit
        };
    }
}
