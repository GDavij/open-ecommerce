namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.SignUpClient;

public record SignUpClientCommand(
    string Email,
    string Password,
    string ConfirmPassword,
    string? FirstName = null,
    string? LastName = null);
