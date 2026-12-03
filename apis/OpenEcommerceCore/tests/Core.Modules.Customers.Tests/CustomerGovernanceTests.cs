using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Application.UseCases.Http.Governance;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.SetCustomerStatus;
using Core.Modules.Customers.Domain.Entities;
using Core.Modules.Customers.Domain.Enums;
using Core.Modules.Customers.Infrastructure.Persistence;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.Customers.Tests;

public class CustomerGovernanceTests
{
    [Fact]
    public async Task SetCustomerStatus_ShouldUpdateStatus_AndReturnSummary()
    {
        var customer = Customer.Create(Guid.NewGuid(), "Maria Silva", "maria@example.com");
        var context = Substitute.For<ICustomersContext>();
        var dbSet = new List<Customer> { customer }.BuildMockDbSet();
        context.Customers.Returns(dbSet);

        var deactivated = await CustomersGovernanceHandlers.HandleCore(
            new SetCustomerStatusCommand(customer.Id, CustomerStatus.Inactive),
            context,
            CancellationToken.None);

        deactivated.ShouldNotBeNull();
        deactivated.Status.ShouldBe("Inactive");
        await context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());

        var reactivated = await CustomersGovernanceHandlers.HandleCore(
            new SetCustomerStatusCommand(customer.Id, CustomerStatus.Active),
            context,
            CancellationToken.None);

        reactivated.ShouldNotBeNull();
        reactivated.Status.ShouldBe("Active");
    }

    [Fact]
    public async Task SetCustomerStatus_ShouldReturnNull_WhenCustomerDoesNotExist()
    {
        var context = Substitute.For<ICustomersContext>();
        var dbSet = new List<Customer>().BuildMockDbSet();
        context.Customers.Returns(dbSet);

        var result = await CustomersGovernanceHandlers.HandleCore(
            new SetCustomerStatusCommand(Guid.NewGuid(), CustomerStatus.Inactive),
            context,
            CancellationToken.None);

        result.ShouldBeNull();
    }
}
