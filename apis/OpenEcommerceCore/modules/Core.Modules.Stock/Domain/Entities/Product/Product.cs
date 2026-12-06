using Core.Modules.Stock.Domain.Contracts.Providers;
using Core.Modules.Stock.Domain.Entities.Product.ProductDetails;
using Core.Modules.Stock.Domain.Entities.Demands;
using Core.Modules.Stock.Domain.Exceptions.Product;

namespace Core.Modules.Stock.Domain.Entities.Product;
/*
 * If Possible Find a better alternative to declare it's Sub Types that not add much complexity to the main class and files in the project
 * the actual method is okay, but not good enough (Much Files on entities)
 */
internal class Product
{
    public Guid Id { get; init; }
    public Brand Brand { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string? SKU { get; private set; }
    public string EAN { get; private set; }
    public string? UPC { get; private set; }
    public decimal Price { get; private set; }
    public int StockUnitCount { get; private set; }
    public int ReservedUnitCount { get; private set; } = 0;
    public DateTime CreatedAt { get; init; }
    public DateTime LastUpdate { get; private set; }

    public int AvailableStockUnitCount => StockUnitCount - ReservedUnitCount;

    // Relationships
    public List<Supplier> Suppliers { get; private set; } = new List<Supplier>();
    public List<ProductTag> Tags { get; private set; } = new List<ProductTag>();

    public List<ProductImage> Images { get; private set; } = new List<ProductImage>();
    // TODO: Apply Polymorphism in List<MeasurementDetail>, List<TechnicalDetail>, List<OtherDetail> 
    public List<MeasurementDetail> Measurements { get; private set; } = new List<MeasurementDetail>();
    public List<TechnicalDetail> TechnicalDetails { get; private set; } = new List<TechnicalDetail>();
    public List<OtherDetail> OtherDetails { get; private set; } = new List<OtherDetail>();
    public List<ProductRestockDemand> ProductRestockDemands { get; private set; } = new List<ProductRestockDemand>();
    
    private Product()
    {}

    public static Product Create(
        Brand brand,
        string name,
        string? description,
        string? sku,
        string ean,
        string? upc,
        decimal price,
        int stockUnitCount,
        IStockDateTimeProvider stockDateTimeProvider) {
        return new Product{
            Id = Guid.NewGuid(),
            Brand = brand,
            Name = name,
            Description = description,
            SKU = sku,
            EAN = ean,
            UPC = upc,
            Price = price,
            StockUnitCount = stockUnitCount,
            ReservedUnitCount = 0,
            CreatedAt = stockDateTimeProvider.UtcNow,
            LastUpdate = stockDateTimeProvider.UtcNow
        };
    }

    public void ReserveStock(int quantity, IStockDateTimeProvider dateTimeProvider)
    {
        if (quantity <= 0)
            throw new InvalidProductException("Reservation quantity must be greater than zero.");
        if (AvailableStockUnitCount < quantity)
            throw new InvalidProductException($"Insufficient stock for product '{Name}'. Available: {AvailableStockUnitCount}, requested: {quantity}.");
        ReservedUnitCount += quantity;
        LastUpdate = dateTimeProvider.UtcNow;
    }

    public void ReleaseStock(int quantity, IStockDateTimeProvider dateTimeProvider)
    {
        if (quantity <= 0)
            throw new InvalidProductException("Release quantity must be greater than zero.");
        ReservedUnitCount = Math.Max(0, ReservedUnitCount - quantity);
        LastUpdate = dateTimeProvider.UtcNow;
    }

    public void DecrementStock(int quantity, IStockDateTimeProvider dateTimeProvider)
    {
        if (quantity <= 0)
            throw new InvalidProductException("Decrement quantity must be greater than zero.");
        ReservedUnitCount = Math.Max(0, ReservedUnitCount - quantity);
        StockUnitCount = Math.Max(0, StockUnitCount - quantity);
        LastUpdate = dateTimeProvider.UtcNow;
    }

    public void IncrementStock(int quantity, IStockDateTimeProvider? dateTimeProvider = null)
    {
        if (quantity <= 0)
            throw new InvalidProductException("Increment quantity must be greater than zero.");
        StockUnitCount += quantity;
        LastUpdate = dateTimeProvider?.UtcNow ?? DateTime.UtcNow;
    }

    public void Revise(
        Brand brand,
        string name,
        string? description,
        string? sku,
        string ean,
        string? upc,
        decimal price,
        int stockUnitCount,
        IEnumerable<ProductTag> tags,
        IStockDateTimeProvider stockDateTimeProvider)
    {
        if (price < 0)
            throw new InvalidProductException("Product price cannot be negative.");
        if (stockUnitCount < ReservedUnitCount)
            throw new InvalidProductException($"Stock count {stockUnitCount} is below the reserved count {ReservedUnitCount}.");
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidProductException("Product name is required.");
        if (string.IsNullOrWhiteSpace(ean))
            throw new InvalidProductException("Product EAN is required.");

        Brand = brand;
        Name = name.Trim();
        Description = description;
        SKU = sku;
        EAN = ean.Trim();
        UPC = upc;
        Price = price;
        StockUnitCount = stockUnitCount;
        Tags = tags.ToList();
        LastUpdate = stockDateTimeProvider.UtcNow;
    }

    public void ReplaceCatalogue(
        IEnumerable<ProductTag> tags,
        IEnumerable<MeasurementDetail> measurements,
        IEnumerable<TechnicalDetail> technicalDetails,
        IEnumerable<OtherDetail> otherDetails)
    {
        Tags = tags.ToList();
        Measurements = measurements.ToList();
        TechnicalDetails = technicalDetails.ToList();
        OtherDetails = otherDetails.ToList();
    }
}
