using Core.Modules.HumanResources.Domain.Exceptions.Collaborators;
using Core.Modules.Shared.Domain.BusinessHierarchy;

namespace Core.Modules.HumanResources.Domain.Entities;

internal sealed class Contract
{
    public Guid Id { get; init; }
    public Collaborator Collaborator { get; init; } = null!;
    public Guid CollaboratorId { get; init; }
    public string Name { get; init; } = string.Empty;
    public ECollaboratorSector Sector { get; init; }
    public List<ContributionYear> ContributionYears { get; init; } = new();
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public decimal MonthlySalary { get; private set; }
    public bool Expired => DateTime.UtcNow > EndDate;
    public bool Broken { get; private set; }
    public bool Deleted { get; private set; }

    public static Contract Open(
        string name,
        ECollaboratorSector sector,
        DateTime startDate,
        DateTime endDate,
        decimal monthlySalary,
        bool broken,
        List<ContributionYear> contributionYears)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidCollaboratorProfileException("Contract name is required.");
        if (endDate <= startDate)
            throw new InvalidCollaboratorProfileException("Contract end date must be after the start date.");
        if (monthlySalary <= 1100)
            throw new InvalidCollaboratorProfileException("Monthly salary must be greater than 1100.");

        return new Contract
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Sector = sector,
            StartDate = startDate,
            EndDate = endDate,
            MonthlySalary = monthlySalary,
            Broken = broken,
            ContributionYears = contributionYears
        };
    }

    public void Break()
    {
        Broken = true;
    }

    public void MarkDeleted()
    {
        Broken = true;
        Deleted = true;
    }

    internal static Contract Persisted(
        Guid id,
        ECollaboratorSector sector,
        DateTime startDate,
        DateTime endDate,
        bool broken = false,
        bool deleted = false,
        Collaborator? collaborator = null)
    {
        return new Contract
        {
            Id = id,
            Sector = sector,
            StartDate = startDate,
            EndDate = endDate,
            Broken = broken,
            Deleted = deleted,
            Collaborator = collaborator!,
            CollaboratorId = collaborator?.Id ?? Guid.Empty
        };
    }
}
