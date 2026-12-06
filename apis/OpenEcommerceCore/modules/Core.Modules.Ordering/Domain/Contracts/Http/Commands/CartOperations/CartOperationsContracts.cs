using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;

namespace Core.Modules.Ordering.Domain.Contracts.Http.Commands.CartOperations;

public record UpdateCartItemQuantityCommand
{
    public Guid CustomerId { get; init; }
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
}

public interface IUpdateCartItemQuantityCommandHandler
{
    Task<ShoppingCartResponse> Handle(UpdateCartItemQuantityCommand request, CancellationToken cancellationToken);
}

public record RemoveFromCartCommand
{
    public Guid CustomerId { get; init; }
    public Guid ProductId { get; init; }
}

public interface IRemoveFromCartCommandHandler
{
    Task<ShoppingCartResponse> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken);
}

public record ClearCartCommand
{
    public Guid CustomerId { get; init; }
}

public interface IClearCartCommandHandler
{
    Task<ShoppingCartResponse> Handle(ClearCartCommand request, CancellationToken cancellationToken);
}

public record GetCustomerCartQuery
{
    public Guid CustomerId { get; init; }
}

public interface IGetCustomerCartQueryHandler
{
    Task<ShoppingCartResponse> Handle(GetCustomerCartQuery request, CancellationToken cancellationToken);
}
