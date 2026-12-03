using Core.Modules.HumanResources.Application.Http.Commands.Collaborators.CreateCollaborator;
using Core.Modules.HumanResources.Domain.Entities;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Shouldly;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Xunit;

namespace Core.Modules.HumanResources.Tests.UseCases.Commands;

public class DriverRegistrationOutboxTests
{
    [Theory]
    [InlineData("Driver", true)]
    [InlineData("Staff", false)]
    [InlineData("Administrator", false)]
    [InlineData(null, false)]
    public async Task Registration_uses_the_enrolled_outbox_and_only_Drivers_produce_couriers(string? role, bool isDriver)
    {
        using var context = new DbContext(new DbContextOptions<DbContext>());
        var outbox = Substitute.For<IDbContextOutbox>();
        var person = Person();

        await CreateCollaboratorCommandHandler.PublishAndSaveAsync(
            context, outbox, person, "synthetic-only", role, CancellationToken.None);

        Received.InOrder(() =>
        {
            outbox.Enroll(context);
            outbox.PublishAsync(Arg.Is<CreatedCollaboratorIntegrationEvent>(e => e.CollaboratorCreated.Id == person.Id), Arg.Any<DeliveryOptions?>());
            outbox.SaveChangesAndFlushMessagesAsync(Arg.Any<CancellationToken>());
        });
        if (isDriver)
        {
            await outbox.Received(1).PublishAsync(Arg.Is<DriverRegisteredIntegrationEvent>(e =>
                e.CollaboratorId == person.Id && e.Name == "Synthetic Driver" && e.PhoneNumber == person.Phone), Arg.Any<DeliveryOptions?>());
        }
        else
        {
            await outbox.DidNotReceive().PublishAsync(Arg.Any<DriverRegisteredIntegrationEvent>(), Arg.Any<DeliveryOptions?>());
        }
    }

    [Fact]
    public async Task Outbox_save_failure_is_propagated_to_the_caller()
    {
        using var context = new DbContext(new DbContextOptions<DbContext>());
        var outbox = Substitute.For<IDbContextOutbox>();
        outbox.SaveChangesAndFlushMessagesAsync(Arg.Any<CancellationToken>()).Returns(_ => Task.FromException(new InvalidOperationException("synthetic transaction failure")));

        await Should.ThrowAsync<InvalidOperationException>(() => CreateCollaboratorCommandHandler.PublishAndSaveAsync(
            context, outbox, Person(), "synthetic-only", "Driver", CancellationToken.None));
    }

    private static Collaborator Person() => Collaborator.Register(
        "Synthetic", "Driver", "Local verification", 30, "synthetic@example.invalid", "11900000000",
        Array.Empty<Address>(), new[]
        {
            Contract.Open("Synthetic", ECollaboratorSector.Stock, DateTime.UtcNow, DateTime.UtcNow.AddYears(1), 1500, false, new List<ContributionYear>())
        }, allowEmptyAddress: true);
}
