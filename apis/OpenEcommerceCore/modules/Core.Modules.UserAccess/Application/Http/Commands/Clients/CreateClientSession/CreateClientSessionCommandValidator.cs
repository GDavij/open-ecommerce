using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.CreateClientSession;
using FluentValidation;

namespace Core.Modules.UserAccess.Application.Http.Commands.Clients.CreateClientSession;

internal class CreateClientSessionCommandValidator : AbstractValidator<CreateClientSessionCommand>
{
    public CreateClientSessionCommandValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Email must not be empty")
            .EmailAddress().WithMessage("Email must be a valid email address")
            .MaximumLength(255).WithMessage("Email must have a maximum of 255 characters");

        RuleFor(c => c.Password)
            .NotEmpty().WithMessage("Password must not be empty")
            .MaximumLength(512).WithMessage("Password must have a maximum of 512 characters");
    }
}
