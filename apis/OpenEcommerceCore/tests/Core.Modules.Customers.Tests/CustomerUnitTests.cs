using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Application.Commands.AddCustomerAddress;
using Core.Modules.Customers.Application.Commands.LogCustomerInteraction;
using Core.Modules.Customers.Application.Commands.UpdateCustomerProfile;
using Core.Modules.Customers.Application.Consumers;
using Core.Modules.Customers.Infrastructure.Persistence;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.AddCustomerAddress;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.LogCustomerInteraction;
using Core.Modules.Customers.Domain.Contracts.Http.Commands.UpdateCustomerProfile;
using Core.Modules.Customers.Domain.Entities;
using Core.Modules.Customers.Domain.Enums;
using Core.Modules.Customers.Domain.Exceptions;
using Core.Modules.Shared.Messaging.IntegrationEvents.UserAccess.Events.Clients;
using Microsoft.Extensions.Logging;
using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Xunit;

namespace Core.Modules.Customers.Tests;

public class CustomerUnitTests
{
    private readonly ICustomersContext _context;

    public CustomerUnitTests()
    {
        _context = Substitute.For<ICustomersContext>();
    }

    [Fact]
    public void Customer_Create_ShouldInitializeWithDefaultValues()
    {
        // Arrange & Act
        var userId = Guid.NewGuid();
        var customer = Customer.Create(userId, "John Doe", "john@example.com", "+123456789");

        // Assert
        customer.ShouldNotBeNull();
        customer.UserId.ShouldBe(userId);
        customer.Name.ShouldBe("John Doe");
        customer.Email.ShouldBe("john@example.com");
        customer.Phone.ShouldBe("+123456789");
        customer.Segment.ShouldBe(CustomerSegment.Standard);
        customer.Status.ShouldBe(CustomerStatus.Active);
        customer.TotalSpend.ShouldBe(0m);
        customer.OrderCount.ShouldBe(0);
    }

    [Fact]
    public void Customer_RecordOrderSpend_ShouldUpgradeToVIP_WhenSpendReachesThreshold()
    {
        // Arrange
        var customer = Customer.Create(Guid.NewGuid(), "Alice Smith", "alice@example.com");

        // Act 1: Initial spend below threshold
        customer.RecordOrderSpend(5000m);
        customer.Segment.ShouldBe(CustomerSegment.Standard);
        customer.OrderCount.ShouldBe(1);
        customer.TotalSpend.ShouldBe(5000m);

        // Act 2: Spend reaches threshold ($10,000)
        customer.RecordOrderSpend(6000m);
        customer.Segment.ShouldBe(CustomerSegment.VIP);
        customer.OrderCount.ShouldBe(2);
        customer.TotalSpend.ShouldBe(11000m);
    }

    [Fact]
    public void CustomerAddress_Create_ShouldThrow_WhenFieldsAreInvalid()
    {
        // Act & Assert
        Should.Throw<InvalidCustomerException>(() =>
            CustomerAddress.Create(Guid.NewGuid(), CustomerAddressType.Shipping, "", "Neighbourhood", "CA", 90210));

        Should.Throw<InvalidCustomerException>(() =>
            CustomerAddress.Create(Guid.NewGuid(), CustomerAddressType.Shipping, "Street", "Neighbourhood", "CA", -5));
    }

    [Fact]
    public void CustomerInteraction_Create_ShouldThrow_WhenNotesAreEmpty()
    {
        // Act & Assert
        Should.Throw<InvalidCustomerException>(() =>
            CustomerInteraction.Create(Guid.NewGuid(), Guid.NewGuid(), "Staff Agent", CustomerInteractionType.Note, ""));
    }

    [Fact]
    public async Task UpdateCustomerProfileCommandHandler_ShouldUpdateFields()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var customer = Customer.Create(userId, "Original Name", "orig@test.com");
        var customers = new List<Customer> { customer }.BuildMockDbSet();
        _context.Customers.Returns(customers);

        var handler = new UpdateCustomerProfileCommandHandler(_context);
        var command = new UpdateCustomerProfileCommand
        {
            UserId = userId,
            Name = "Updated Name",
            Phone = "+987654321"
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe("Updated Name");
        result.Phone.ShouldBe("+987654321");
        customer.Name.ShouldBe("Updated Name");
        await _context.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddCustomerAddressCommandHandler_ShouldPersistAddress()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var customer = Customer.Create(userId, "Bob Ross", "bob@art.com");
        var customers = new List<Customer> { customer }.BuildMockDbSet();
        var addresses = new List<CustomerAddress>().BuildMockDbSet();
        _context.Customers.Returns(customers);
        _context.Addresses.Returns(addresses);

        var handler = new AddCustomerAddressCommandHandler(_context);
        var command = new AddCustomerAddressCommand
        {
            UserId = userId,
            Type = CustomerAddressType.Shipping,
            Street = "Canvas Street 101",
            Neighbourhood = "Art District",
            State = "FL",
            ZipCode = 33101,
            IsDefault = true
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.Street.ShouldBe("Canvas Street 101");
        result.State.ShouldBe("FL");
        result.ZipCode.ShouldBe(33101);
        result.IsDefault.ShouldBeTrue();

        _context.Addresses.Received(1).Add(Arg.Is<CustomerAddress>(a =>
            a.CustomerId == customer.Id &&
            a.Street == "Canvas Street 101" &&
            a.ZipCode == 33101));
        await _context.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LogCustomerInteractionCommandHandler_ShouldPersistInteraction()
    {
        // Arrange
        var customer = Customer.Create(Guid.NewGuid(), "Jane Eyre", "jane@novel.com");
        var customers = new List<Customer> { customer }.BuildMockDbSet();
        var interactions = new List<CustomerInteraction>().BuildMockDbSet();
        _context.Customers.Returns(customers);
        _context.Interactions.Returns(interactions);

        var handler = new LogCustomerInteractionCommandHandler(_context);
        var staffId = Guid.NewGuid();
        var command = new LogCustomerInteractionCommand
        {
            CustomerId = customer.Id,
            StaffCollaboratorId = staffId,
            StaffName = "Support Rep Alex",
            Type = CustomerInteractionType.SupportCall,
            Notes = "Customer called to inquire about VIP perks."
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.CustomerId.ShouldBe(customer.Id);
        result.StaffName.ShouldBe("Support Rep Alex");
        result.Type.ShouldBe(CustomerInteractionType.SupportCall.ToString());
        result.Notes.ShouldBe("Customer called to inquire about VIP perks.");

        _context.Interactions.Received(1).Add(Arg.Is<CustomerInteraction>(i =>
            i.CustomerId == customer.Id &&
            i.StaffName == "Support Rep Alex" &&
            i.Type == CustomerInteractionType.SupportCall));
        await _context.SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ClientCreatedConsumer_ShouldProvisionCustomerRecord_WhenEventArrives()
    {
        // Arrange
        var customers = new List<Customer>().BuildMockDbSet();
        _context.Customers.Returns(customers);

        var logger = Substitute.For<ILogger<ClientCreatedConsumer>>();
        var consumer = new ClientCreatedConsumer(_context, logger);
        var clientId = Guid.NewGuid();
        var message = ClientCreatedIntegrationEvent.CreateEvent(
            clientId: clientId,
            clientModuleId: Guid.NewGuid(),
            email: "newclient@shop.com",
            firstName: "Carlos",
            lastName: "Gomez",
            createdAt: DateTime.UtcNow);

        // Act
        await consumer.Consume(message, CancellationToken.None);

        // Assert
        _context.Customers.Received(1).Add(Arg.Is<Customer>(c =>
            c.UserId == clientId &&
            c.Email == "newclient@shop.com" &&
            c.Name == "Carlos Gomez"));
        await _context.SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
