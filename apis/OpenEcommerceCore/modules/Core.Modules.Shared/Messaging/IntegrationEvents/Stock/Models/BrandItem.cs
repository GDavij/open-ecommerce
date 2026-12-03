using System;
using System.Collections.Generic;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

public record BrandItem
{
    public Guid Id { get; init; }
    public string Name { get; init; } = default!;
    public string Description { get; init; } = default!;
    public List<Guid> ProductsIds { get; init; } = new List<Guid>();
    
    private BrandItem()
    {}

    public static BrandItem Create(
        Guid id,
        string name,
        string description,
        List<Guid> productsIds)
    {
        return new BrandItem
        {
            Id = id,
            Name = name,
            Description = description,
            ProductsIds = productsIds
        };
    }
}
