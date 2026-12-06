using Core.Modules.Shared.Domain.ResultObjects;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.CreateAdministrator;

public record CreateAdministratorCommand
{
    public string Email { get; init; } = default!; 
    public string Password { get; init; } = default!; 
    public string? Authorization { get; init; }  
}

public record PartialCreateAdministratorCommand 
{
    public string Email { get; init; } = default!;
    public string Password { get; init; } = default!;
}
