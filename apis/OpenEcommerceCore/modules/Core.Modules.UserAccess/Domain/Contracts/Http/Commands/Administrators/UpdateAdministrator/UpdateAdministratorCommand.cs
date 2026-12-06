using System;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.UpdateAdministrator;

public record UpdateAdministratorCommand
{
    public Guid Id { get; init; }
    public string Email { get; init; } = default!;
    public string? Password { get; init; }
}

public record PartialUpdateAdministratorCommand(string Email, string? Password);
