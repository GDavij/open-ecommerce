using Core.Modules.Shared.Domain.BusinessHierarchy;

namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.SharedSchemas;


public record ContractRequestSchema
{
    public string Name { get; init; } = default!;
    public ECollaboratorSector Sector { get; init; }
    public List<ContributionYears> ContributionsYears { get; init; } = default!;
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public decimal MonthlySalary { get; init; }
    public bool Broken { get; init; }

    public record ContributionYears
    {
        public int Year { get; init; }
        public List<WorkHour> WorkHours { get; init; } = default!;

        public record WorkHour
        {
            public DateTime Date { get; init; }
            public TimeSpan Start { get; init; }
            public TimeSpan End { get; init; }
        }
    }
}