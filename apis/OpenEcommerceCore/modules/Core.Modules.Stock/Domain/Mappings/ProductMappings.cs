using System.Linq;
using Core.Modules.Shared.Messaging.IntegrationEvents.Stock.Models;
using Core.Modules.Stock.Domain.Entities.Product;

namespace Core.Modules.Stock.Domain.Mappings;

internal static class ProductMappings
{
    public static ProductSummary MapToProductSummary(this Product product)
    {
        return ProductSummary.Create(
            id: product.Id,
            brand: BrandItem.Create(
                id: product.Brand.Id,
                description: product.Brand.Description ?? string.Empty,
                name: product.Brand.Name,
                productsIds: product.Brand.Products.Select(b => b.Id).ToList()),
            name: product.Name,
            description: product.Description,
            price: product.Price,
            stockUnitCount: product.StockUnitCount,
            createdAt: product.CreatedAt,
            lastUpdate: product.LastUpdate,
            tags: product.Tags.Select(t => ProductTagItem.Create(
                id: t.Id,
                name: t.Name,
                taggedProductsIds: t.TaggedProducts.Select(tp => tp.Id).ToList()
            )).ToList(),
            images: product.Images.Select(i => ProductImageItem.Create(
                id: i.Id,
                description: i.Description,
                productId: i.Product.Id,
                url: i.Url
            )).ToList(),
            measurements: product.Measurements.Select(m => ProductDetailItem.Create(
                id: m.Id,
                productId: m.Product.Id,
                showOrder: m.ShowOrder,
                name: m.Name,
                value: m.Value,
                measureUnit: m.MeasureUnit is null ? null : MeasureUnitItem.Create(
                    id: m.MeasureUnit.Id,
                    name: m.MeasureUnit.Name,
                    shortName: m.MeasureUnit.ShortName,
                    symbol: m.MeasureUnit.Symbol
                )
            )).ToList(),
            technicalDetails: product.TechnicalDetails.Select(t => ProductDetailItem.Create(
                id: t.Id,
                productId: t.Product.Id,
                showOrder: t.ShowOrder,
                name: t.Name,
                value: t.Value,
                measureUnit: t.MeasureUnit is null ? null : MeasureUnitItem.Create(
                    id: t.MeasureUnit.Id,
                    name: t.MeasureUnit.Name,
                    shortName: t.MeasureUnit.ShortName,
                    symbol: t.MeasureUnit.Symbol
                )
            )).ToList(),
            otherDetails: product.OtherDetails.Select(o => ProductDetailItem.Create(
                id: o.Id,
                productId: o.Product.Id,
                showOrder: o.ShowOrder,
                name: o.Name,
                value: o.Value,
                measureUnit: o.MeasureUnit is null ? null : MeasureUnitItem.Create(
                    id: o.MeasureUnit.Id,
                    name: o.MeasureUnit.Name,
                    shortName: o.MeasureUnit.ShortName,
                    symbol: o.MeasureUnit.Symbol
                )
            )).ToList()
        );
    }
}
