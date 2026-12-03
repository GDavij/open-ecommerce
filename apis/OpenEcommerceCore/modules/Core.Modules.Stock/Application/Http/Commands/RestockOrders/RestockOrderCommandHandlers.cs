using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Commands.RestockOrders;
using Core.Modules.Stock.Domain.Contracts.Providers;
using Core.Modules.Stock.Domain.Entities.RestockOrder;
using Core.Modules.Stock.Domain.Exceptions.Product;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Http.Commands.RestockOrders;

internal class CreateRestockOrderCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IStockDateTimeProvider _dateTimeProvider;

    public CreateRestockOrderCommandHandler(IStockContext dbContext, IStockDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<CreateRestockOrderCommandResponse> Handle(CreateRestockOrderCommand command, CancellationToken cancellationToken)
    {
        var items = command.Items.Select(i => RestockOrderItem.Create(i.ProductId, i.Quantity, i.ExpectedUnitCost)).ToList();
        var totalCost = items.Sum(i => i.TotalExpectedCost);
        var order = RestockOrder.Create(command.SupplierId, items, totalCost, _dateTimeProvider.UtcNow);

        await _dbContext.RestockOrders.AddAsync(order, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CreateRestockOrderCommandResponse(order.Id, order.SupplierId, order.Status, order.TotalExpectedCost, order.CreatedAt);
    }
}

internal class CancelRestockOrderCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IStockDateTimeProvider _dateTimeProvider;

    public CancelRestockOrderCommandHandler(IStockContext dbContext, IStockDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<CancelRestockOrderCommandResponse> Handle(CancelRestockOrderCommand command, CancellationToken cancellationToken)
    {
        var order = await _dbContext.RestockOrders
            .FirstOrDefaultAsync(o => o.Id == command.Id, cancellationToken);

        if (order is null)
            throw new InvalidProductException($"Restock order '{command.Id}' was not found.");

        order.Cancel(_dateTimeProvider.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CancelRestockOrderCommandResponse(order.Id, order.Status, order.CancelledAt!.Value);
    }
}

internal class SendDemandMessageCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IStockDateTimeProvider _dateTimeProvider;

    public SendDemandMessageCommandHandler(IStockContext dbContext, IStockDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<SendDemandMessageCommandResponse> Handle(SendDemandMessageCommand command, CancellationToken cancellationToken)
    {
        var order = await _dbContext.RestockOrders
            .Include(o => o.Messages)
            .FirstOrDefaultAsync(o => o.Id == command.RestockOrderId, cancellationToken);

        if (order is null)
            throw new InvalidProductException($"Restock order '{command.RestockOrderId}' was not found.");

        order.SendDemandMessage(command.SenderCollaboratorId, command.SenderSector, command.Content, _dateTimeProvider.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var addedMessage = order.Messages.Last();
        return new SendDemandMessageCommandResponse(addedMessage.Id, order.Id, order.Status, addedMessage.SentAt);
    }
}

internal class ReceiveRestockShipmentCommandHandler
{
    private readonly IStockContext _dbContext;
    private readonly IStockDateTimeProvider _dateTimeProvider;

    public ReceiveRestockShipmentCommandHandler(IStockContext dbContext, IStockDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<ReceiveRestockShipmentCommandResponse> Handle(ReceiveRestockShipmentCommand command, CancellationToken cancellationToken)
    {
        var order = await _dbContext.RestockOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == command.RestockOrderId, cancellationToken);

        if (order is null)
            throw new InvalidProductException($"Restock order '{command.RestockOrderId}' was not found.");

        order.ReceiveShipment(_dateTimeProvider.UtcNow);

        var productIds = order.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _dbContext.Products
            .Where(p => productIds.Contains(p.Id))
            .ToListAsync(cancellationToken);

        foreach (var item in order.Items)
        {
            var product = products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product is not null)
            {
                product.IncrementStock(item.Quantity, _dateTimeProvider);
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ReceiveRestockShipmentCommandResponse(order.Id, order.Status, order.FulfilledAt!.Value);
    }
}

public class CreateRestockOrderCommandValidator : AbstractValidator<CreateRestockOrderCommand>
{
    public CreateRestockOrderCommandValidator()
    {
        RuleFor(x => x.SupplierId).NotEmpty();
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.Quantity).GreaterThan(0);
            item.RuleFor(i => i.ExpectedUnitCost).GreaterThanOrEqualTo(0);
        });
    }
}

public class CancelRestockOrderCommandValidator : AbstractValidator<CancelRestockOrderCommand>
{
    public CancelRestockOrderCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class SendDemandMessageCommandValidator : AbstractValidator<SendDemandMessageCommand>
{
    public SendDemandMessageCommandValidator()
    {
        RuleFor(x => x.RestockOrderId).NotEmpty();
        RuleFor(x => x.SenderCollaboratorId).NotEmpty();
        RuleFor(x => x.SenderSector).NotEmpty();
        RuleFor(x => x.Content).NotEmpty().MaximumLength(2000);
    }
}

public class ReceiveRestockShipmentCommandValidator : AbstractValidator<ReceiveRestockShipmentCommand>
{
    public ReceiveRestockShipmentCommandValidator()
    {
        RuleFor(x => x.RestockOrderId).NotEmpty();
    }
}
