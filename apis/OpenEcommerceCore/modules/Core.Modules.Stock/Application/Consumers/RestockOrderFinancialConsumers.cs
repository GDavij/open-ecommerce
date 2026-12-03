using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.Finance.Events;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Application.Consumers;

internal class RestockOrderApprovedConsumer(IStockContext dbContext)
{
    public async Task Consume(RestockOrderApprovedIntegrationEvent message, CancellationToken cancellationToken)
    {
        var order = await dbContext.RestockOrders
            .FirstOrDefaultAsync(o => o.Id == message.RestockOrderId, cancellationToken);

        if (order is not null && order.Status == RestockOrderStatus.PendingFinancialApproval)
        {
            order.Approve(message.ApprovedAtUtc);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}

internal class RestockOrderDeniedConsumer(IStockContext dbContext)
{
    public async Task Consume(RestockOrderDeniedIntegrationEvent message, CancellationToken cancellationToken)
    {
        var order = await dbContext.RestockOrders
            .FirstOrDefaultAsync(o => o.Id == message.RestockOrderId, cancellationToken);

        if (order is not null && order.Status == RestockOrderStatus.PendingFinancialApproval)
        {
            order.Deny(message.Reason, message.DeniedAtUtc);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
