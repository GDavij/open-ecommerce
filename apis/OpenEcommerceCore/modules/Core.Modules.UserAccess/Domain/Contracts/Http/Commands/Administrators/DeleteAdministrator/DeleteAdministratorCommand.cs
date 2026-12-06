using System;
using Core.Modules.Shared.Domain.ResultObjects;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.DeleteAdministrator;

public record DeleteAdministratorCommand(Guid Id);
