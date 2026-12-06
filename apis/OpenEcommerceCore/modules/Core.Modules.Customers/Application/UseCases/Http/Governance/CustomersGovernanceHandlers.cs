using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.SetCustomerStatus;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Modules.Customers.Application.UseCases.Http.Governance;

/// <summary>
/// Wolverine handlers for administrative customer registration governance.
/// </summary>
public sealed class CustomersGovernanceHandlers
{
    public static Task<CustomerSummaryResponse?> Handle(
        SetCustomerStatusCommand command,
        IServiceProvider services,
        CancellationToken cancellationToken) =>
        HandleCore(command, services.GetRequiredService<ICustomersContext>(), cancellationToken);

    internal static async Task<CustomerSummaryResponse?> HandleCore(
        SetCustomerStatusCommand command,
        ICustomersContext context,
        CancellationToken cancellationToken)
    {
        var customer = await context.Customers
            .FirstOrDefaultAsync(c => c.Id == command.CustomerId, cancellationToken);

        if (customer is null)
            return null;

        customer.UpdateStatus(command.Status);
        await context.SaveChangesAsync(cancellationToken);

        return new CustomerSummaryResponse
        {
            Id = customer.Id,
            UserId = customer.UserId,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Segment = customer.Segment.ToString(),
            Status = customer.Status.ToString(),
            TotalSpend = customer.TotalSpend,
            OrderCount = customer.OrderCount,
            CreatedAt = customer.CreatedAt
        };
    }
}
