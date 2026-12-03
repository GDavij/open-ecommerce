using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;

namespace Core.Modules.Ordering.Domain.Contracts.Http.Commands.AddCartItem;

public record AddCartItemCommand
{
    public Guid CustomerId { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = default!;
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
}

public interface IAddCartItemCommandHandler
{
    Task<ShoppingCartResponse> Handle(AddCartItemCommand request, CancellationToken cancellationToken);
}
