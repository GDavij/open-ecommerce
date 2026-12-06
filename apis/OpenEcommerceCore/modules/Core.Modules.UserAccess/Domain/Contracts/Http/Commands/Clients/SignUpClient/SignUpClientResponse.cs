using System;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.SignUpClient;

public record SignUpClientResponse(
    Guid Id,
    Guid ClientModuleId,
    string Email,
    DateTime CreatedAt);
