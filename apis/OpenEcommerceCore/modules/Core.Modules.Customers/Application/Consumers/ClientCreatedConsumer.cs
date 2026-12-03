using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Infrastructure.Persistence;
using Core.Modules.Customers.Domain.Entities;
using Core.Modules.Shared.Messaging.IntegrationEvents.UserAccess.Events.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Core.Modules.Customers.Application.Consumers;

internal class ClientCreatedConsumer
{
    private readonly ICustomersContext _context;
    private readonly ILogger<ClientCreatedConsumer> _logger;

    public ClientCreatedConsumer(ICustomersContext context, ILogger<ClientCreatedConsumer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Consume(ClientCreatedIntegrationEvent message, CancellationToken cancellationToken)
    {
        var existing = await _context.Customers
            .FirstOrDefaultAsync(c => c.UserId == message.ClientId || c.Email == message.Email, cancellationToken);

        if (existing is not null)
        {
            _logger.LogInformation("Customer record already exists for UserId {UserId} or email {Email}.", message.ClientId, message.Email);
            return;
        }

        var name = $"{message.FirstName} {message.LastName}".Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            name = message.Email;
        }

        var customer = Customer.Create(
            userId: message.ClientId,
            name: name,
            email: message.Email,
            phone: null,
            createdAt: message.CreatedAt);

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Provisioned CRM Customer record {CustomerId} for UserId {UserId}.", customer.Id, message.ClientId);
    }
}
