using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.SharedSchemas;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Microsoft.AspNetCore.Http;

namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.JobApplications.SendJobApplication;

public record SendJobApplicationCommand 
{
    public string FirstName { get; init; } = default!;
    public string? LastName { get; init; }
    public string Email { get; init; } = default!;
    public string Phone { get; init; } = default!;
    public int Age { get; init; }
    public ECollaboratorSector Sector { get; init; }
    public IFormFile Resume { get; init; } = default!;
    public List<SocialLinkRequestSchema> SocialLinks { get; init; } = default!;
}
