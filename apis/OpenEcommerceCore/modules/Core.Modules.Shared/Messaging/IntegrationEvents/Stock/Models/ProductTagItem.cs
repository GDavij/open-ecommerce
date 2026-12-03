using System;
using System.Collections.Generic;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

public record ProductTagItem
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public List<Guid> TaggedProductsIds { get; init; } = new List<Guid>();
    
    private ProductTagItem()
    {}

    public static ProductTagItem Create(
        Guid id,
        string name,
        List<Guid> taggedProductsIds)
    {
        return new ProductTagItem
        {
            Id = id,
            Name = name,
            TaggedProductsIds = taggedProductsIds
        };
    }
}
