using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Ordering.Infrastructure.Persistence;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.AddCartItem;
using Core.Modules.Ordering.Domain.Contracts.Http.Commands.CartOperations;
using Core.Modules.Ordering.Domain.Contracts.Http.Models;
using Core.Modules.Ordering.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Ordering.Application.Commands.Cart;

public class AddCartItemCommandValidator : AbstractValidator<AddCartItemCommand>
{
    public AddCartItemCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("CustomerId is required.");
        RuleFor(x => x.ProductId).NotEmpty().WithMessage("ProductId is required.");
        RuleFor(x => x.ProductName).NotEmpty().WithMessage("ProductName is required.");
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0).WithMessage("UnitPrice cannot be negative.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than zero.");
    }
}

public class UpdateCartItemQuantityCommandValidator : AbstractValidator<UpdateCartItemQuantityCommand>
{
    public UpdateCartItemQuantityCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("CustomerId is required.");
        RuleFor(x => x.ProductId).NotEmpty().WithMessage("ProductId is required.");
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0).WithMessage("Quantity cannot be negative.");
    }
}

public class RemoveFromCartCommandValidator : AbstractValidator<RemoveFromCartCommand>
{
    public RemoveFromCartCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("CustomerId is required.");
        RuleFor(x => x.ProductId).NotEmpty().WithMessage("ProductId is required.");
    }
}

public class ClearCartCommandValidator : AbstractValidator<ClearCartCommand>
{
    public ClearCartCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("CustomerId is required.");
    }
}

public class GetCustomerCartQueryValidator : AbstractValidator<GetCustomerCartQuery>
{
    public GetCustomerCartQueryValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("CustomerId is required.");
    }
}

internal class CartHandlers :
    IAddCartItemCommandHandler,
    IUpdateCartItemQuantityCommandHandler,
    IRemoveFromCartCommandHandler,
    IClearCartCommandHandler,
    IGetCustomerCartQueryHandler
{
    private readonly IOrderingContext _context;

    public CartHandlers(IOrderingContext context)
    {
        _context = context;
    }

    private async Task<ShoppingCart> GetOrCreateCart(System.Guid customerId, CancellationToken cancellationToken)
    {
        var cart = await _context.ShoppingCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId, cancellationToken);

        if (cart is null)
        {
            cart = ShoppingCart.Create(customerId);
            _context.ShoppingCarts.Add(cart);
        }

        return cart;
    }

    private static ShoppingCartResponse MapCart(ShoppingCart cart)
    {
        return new ShoppingCartResponse
        {
            Id = cart.Id,
            CustomerId = cart.CustomerId,
            Subtotal = cart.Subtotal,
            Items = cart.Items.Select(i => new ShoppingCartItemResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                TotalPrice = i.TotalPrice
            }).ToList()
        };
    }

    public async Task<ShoppingCartResponse> Handle(AddCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await GetOrCreateCart(request.CustomerId, cancellationToken);
        cart.AddItem(request.ProductId, request.ProductName, request.UnitPrice, request.Quantity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapCart(cart);
    }

    public async Task<ShoppingCartResponse> Handle(UpdateCartItemQuantityCommand request, CancellationToken cancellationToken)
    {
        var cart = await GetOrCreateCart(request.CustomerId, cancellationToken);
        cart.UpdateItemQuantity(request.ProductId, request.Quantity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapCart(cart);
    }

    public async Task<ShoppingCartResponse> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await GetOrCreateCart(request.CustomerId, cancellationToken);
        cart.RemoveItem(request.ProductId);
        await _context.SaveChangesAsync(cancellationToken);
        return MapCart(cart);
    }

    public async Task<ShoppingCartResponse> Handle(ClearCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await GetOrCreateCart(request.CustomerId, cancellationToken);
        cart.Clear();
        await _context.SaveChangesAsync(cancellationToken);
        return MapCart(cart);
    }

    public async Task<ShoppingCartResponse> Handle(GetCustomerCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await GetOrCreateCart(request.CustomerId, cancellationToken);
        return MapCart(cart);
    }
}
