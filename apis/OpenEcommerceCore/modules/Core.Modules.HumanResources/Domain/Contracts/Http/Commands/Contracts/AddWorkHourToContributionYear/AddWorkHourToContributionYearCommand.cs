
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.AddWorkHourToContributionYear;

public record AddWorkHourToContributionYearCommand 
{
    public Guid ContractId { get; init; }
    public WorkHourRequestSchema WorkHour { get; init; } = default!;

    public record WorkHourRequestSchema
    {
        public DateTime Date { get; init; }
        public TimeSpan Start { get; init; }
        public TimeSpan End { get; init; }
    }
}
