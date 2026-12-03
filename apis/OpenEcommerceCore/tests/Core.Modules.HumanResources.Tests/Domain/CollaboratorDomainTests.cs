using Core.Modules.HumanResources.Domain.Entities;
using Core.Modules.HumanResources.Domain.Enums;
using Core.Modules.HumanResources.Domain.Exceptions.Collaborators;
using Core.Modules.HumanResources.Domain.Exceptions.JobApplication;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Shouldly;
using Xunit;

namespace Core.Modules.HumanResources.Tests.Domain;

public class CollaboratorDomainTests
{
    [Fact]
    public void Register_ShouldKeepAValidatedProfileWithItsAddressAndContract()
    {
        var state = new State
        {
            Id = Guid.NewGuid(),
            Name = "São Paulo",
            ShortName = "SP",
            Addresses = new List<Address>()
        };
        var address = Address.Create(state, " Centro ", " Rua A ", 1001000);
        var contract = Contract.Open(
            " Stock ",
            ECollaboratorSector.Stock,
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1),
            2000m,
            false,
            new List<ContributionYear>());

        var collaborator = Collaborator.Register(
            " Ana ",
            " Silva ",
            " Buyer ",
            30,
            " Ana@Example.com ",
            " 11 98888-7777 ",
            new[] { address },
            new[] { contract });

        collaborator.FirstName.ShouldBe("Ana");
        collaborator.LastName.ShouldBe("Silva");
        collaborator.Email.ShouldBe("Ana@Example.com");
        collaborator.Phone.ShouldBe("11 98888-7777");
        collaborator.Addresses.Single().Street.ShouldBe("Rua A");
        collaborator.Contracts.Single().Name.ShouldBe("Stock");
        collaborator.Contracts.Single().MonthlySalary.ShouldBe(2000m);
    }

    [Fact]
    public void Register_ShouldRejectAnUnderageCollaborator()
    {
        var state = new State
        {
            Id = Guid.NewGuid(),
            Name = "São Paulo",
            ShortName = "SP",
            Addresses = new List<Address>()
        };

        Should.Throw<InvalidCollaboratorProfileException>(() => Collaborator.Register(
            "Ana",
            null,
            "Buyer",
            12,
            "ana@example.com",
            "11988887777",
            new[] { Address.Create(state, "Centro", "Rua A", 1001000) },
            new[]
            {
                Contract.Open("Stock", ECollaboratorSector.Stock, DateTime.UtcNow, DateTime.UtcNow.AddYears(1), 2000m, false, new List<ContributionYear>())
            }));
    }

    [Fact]
    public void CorrectProfile_ShouldReplaceTheStoredProfile()
    {
        var collaborator = Collaborator.Persisted(Guid.NewGuid(), "Old", "old@example.com");

        collaborator.CorrectProfile("New", null, "Updated", 40, "new@example.com", "11988887777");

        collaborator.FirstName.ShouldBe("New");
        collaborator.LastName.ShouldBeNull();
        collaborator.Description.ShouldBe("Updated");
        collaborator.Age.ShouldBe(40);
        collaborator.Email.ShouldBe("new@example.com");
    }

    [Fact]
    public void Contract_Open_ShouldRejectASalaryAtTheFloor()
    {
        Should.Throw<InvalidCollaboratorProfileException>(() => Contract.Open(
            "Stock",
            ECollaboratorSector.Stock,
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1),
            1100m,
            false,
            new List<ContributionYear>()));
    }

    [Fact]
    public void Contract_BreakAndMarkDeleted_ShouldCloseTheContract()
    {
        var contract = Contract.Open(
            "Stock",
            ECollaboratorSector.Stock,
            DateTime.UtcNow,
            DateTime.UtcNow.AddYears(1),
            2000m,
            false,
            new List<ContributionYear>());

        contract.Break();
        contract.Broken.ShouldBeTrue();
        contract.Deleted.ShouldBeFalse();

        contract.MarkDeleted();
        contract.Deleted.ShouldBeTrue();
        contract.Broken.ShouldBeTrue();
    }

    [Fact]
    public void Address_Create_ShouldRejectABlankStreet()
    {
        var state = new State
        {
            Id = Guid.NewGuid(),
            Name = "São Paulo",
            ShortName = "SP",
            Addresses = new List<Address>()
        };

        Should.Throw<InvalidCollaboratorProfileException>(() => Address.Create(state, "Centro", " ", 1001000));
    }

    [Fact]
    public void JobApplication_Submit_ShouldStartOnDatabaseAndMoveWhenAsked()
    {
        var application = JobApplication.Submit(
            "Carlos",
            "Silva",
            "carlos@example.com",
            "11988887777",
            28,
            ECollaboratorSector.Stock,
            "https://files.local/resume.pdf",
            new List<SocialLink>(),
            DateTime.UtcNow);

        application.ProcessStep.ShouldBe(ApplicationProcess.OnDatabase);

        application.MoveTo(ApplicationProcess.Interview);

        application.ProcessStep.ShouldBe(ApplicationProcess.Interview);
    }

    [Fact]
    public void JobApplication_Submit_ShouldRejectAMissingResume()
    {
        Should.Throw<InvalidJobApplicationDetailsException>(() => JobApplication.Submit(
            "Carlos",
            null,
            "carlos@example.com",
            "11988887777",
            28,
            ECollaboratorSector.Stock,
            " ",
            new List<SocialLink>(),
            DateTime.UtcNow));
    }
}
