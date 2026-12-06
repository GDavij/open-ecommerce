using Core.Modules.HumanResources.Application.Http.Commands.Collaborators.CreateCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.CreateCollaborator;
using Core.Modules.Shared.Domain.Constants;
using Shouldly;
using Xunit;

namespace Core.Modules.HumanResources.Tests.UseCases.Commands;

public class DriverRoleCommandTests
{
    [Fact]
    public void CreateCollaboratorCommand_AcceptsDriver_AndKeepsAdministrator()
    {
        var validator = new CreateCollaboratorCommandValidator();

        var driver = validator.Validate(new CreateCollaboratorCommand
        {
            Role = BuiltInRoles.Driver,
            Contracts = []
        });
        driver.Errors.ShouldNotContain(error => error.PropertyName == nameof(CreateCollaboratorCommand.Role));

        var administrator = validator.Validate(new CreateCollaboratorCommand
        {
            Role = BuiltInRoles.Administrator,
            Contracts = []
        });
        administrator.Errors.ShouldNotContain(error => error.PropertyName == nameof(CreateCollaboratorCommand.Role));

        var unknown = validator.Validate(new CreateCollaboratorCommand
        {
            Role = "Courier",
            Contracts = []
        });
        unknown.Errors.ShouldContain(error => error.PropertyName == nameof(CreateCollaboratorCommand.Role));
    }
}
