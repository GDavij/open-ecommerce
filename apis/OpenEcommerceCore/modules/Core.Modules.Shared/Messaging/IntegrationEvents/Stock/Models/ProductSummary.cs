using System;
using System.Collections.Generic;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;

public record ProductSummary
{
    public Guid Id { get; init; }
    public BrandItem Brand { get; init; } = default!;
    public string Name { get; init; } = default!;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int StockUnitCount { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime LastUpdate { get; init; }

    public List<ProductTagItem> Tags { get; init; } = new();
    public List<ProductImageItem> Images { get; init; } = new();
    public List<ProductDetailItem> Measurements { get; init; } = new();
    public List<ProductDetailItem> TechnicalDetails { get; init; } = new();
    public List<ProductDetailItem> OtherDetails { get; init; } = new();

    private ProductSummary()
    {}

    public static ProductSummary Create(
        Guid id,
        BrandItem brand,
        string name,
        string? description,
        decimal price,
        int stockUnitCount,
        DateTime createdAt,
        DateTime lastUpdate,
        List<ProductTagItem> tags,
        List<ProductImageItem> images,
        List<ProductDetailItem> measurements,
        List<ProductDetailItem> technicalDetails,
        List<ProductDetailItem> otherDetails)
    {
        return new ProductSummary
        {
            Id = id,
            Brand = brand,
            Name = name,
            Description = description,
            Price = price,
            StockUnitCount = stockUnitCount,
            CreatedAt = createdAt,
            LastUpdate = lastUpdate,
            Tags = tags,
            Images = images,
            Measurements = measurements,
            TechnicalDetails = technicalDetails,
            OtherDetails = otherDetails
        };
    }
}
