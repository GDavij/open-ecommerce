namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.CreateClientSession;

public record CreateClientSessionCommand(
        string Email,
        string Password);
