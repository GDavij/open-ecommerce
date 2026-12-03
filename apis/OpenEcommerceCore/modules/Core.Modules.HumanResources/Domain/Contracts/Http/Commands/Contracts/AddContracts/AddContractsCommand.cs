using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.SharedSchemas;

namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.AddContracts;

public record AddContractsCommand 
{
    public Guid CollaboratorId { get; init; }
    public List<ContractRequestSchema> Contracts { get; init; } = default!;
};
