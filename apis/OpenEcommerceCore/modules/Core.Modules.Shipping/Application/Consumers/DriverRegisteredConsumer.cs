using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Shipping.Application.Consumers;

public sealed class DriverRegisteredConsumer
{
    public async Task Handle(
        DriverRegisteredIntegrationEvent message,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        if (await context.Couriers.AnyAsync(c => c.Id == message.CollaboratorId, cancellationToken))
            return;

        var courier = Courier.RegisterDriver(message.CollaboratorId, message.Name, message.PhoneNumber);
        await context.Couriers.AddAsync(courier, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
