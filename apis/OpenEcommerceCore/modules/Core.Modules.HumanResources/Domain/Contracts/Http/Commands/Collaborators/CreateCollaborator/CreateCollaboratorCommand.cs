using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.SharedSchemas;

namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.CreateCollaborator;

public record CreateCollaboratorCommand 
{
    public string FirstName { get; init; } = default!;
    public string? LastName { get; init; }
    public string Description { get; init; } = default!;
    public int Age { get; init; }
    public string Email { get; init; } = default!;
    public string Phone { get; init; } = default!;
    public string Password { get; init; } = default!;
    public string? Role { get; init; }
    public List<ContractRequestSchema> Contracts { get; init; } = default!;
    public List<SocialLinkRequestSchema> SocialLinks { get; init; } = default!; 
    public List<AddressRequestSchema> Addresses { get; init; } = default!;
};



