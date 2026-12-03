using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

public record ProductImageItem
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string Description { get; init; } = default!;
    public string Url { get; init; } = default!;
    
    private ProductImageItem()
    {}

    public static ProductImageItem Create(
        Guid id,
        Guid productId,
        string description,
        string url)
    {
        return new ProductImageItem
        {
            Id = id,
            ProductId = productId,
            Description = description,
            Url = url
        };
    }
}
