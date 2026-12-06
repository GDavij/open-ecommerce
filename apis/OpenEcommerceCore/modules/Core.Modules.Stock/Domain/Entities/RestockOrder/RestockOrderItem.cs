using System;
using Core.Modules.Stock.Domain.Entities.RestockOrder;

namespace Core.Modules.Stock.Domain.Entities.RestockOrder;

internal class RestockOrderItem
{
    public Guid Id { get; init; }
    public Guid RestockOrderId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; private set; }
    public decimal ExpectedUnitCost { get; private set; }
    public decimal TotalExpectedCost => Quantity * ExpectedUnitCost;

    private RestockOrderItem()
    {
    }

    public static RestockOrderItem Create(Guid productId, int quantity, decimal expectedUnitCost)
    {
        return new RestockOrderItem
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Quantity = quantity,
            ExpectedUnitCost = expectedUnitCost
        };
    }
}
