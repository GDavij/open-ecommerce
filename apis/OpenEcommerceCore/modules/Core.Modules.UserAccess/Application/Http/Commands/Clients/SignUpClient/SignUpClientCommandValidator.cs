using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.SignUpClient;
using FluentValidation;

namespace Core.Modules.UserAccess.Application.Http.Commands.Clients.SignUpClient;

internal class SignUpClientCommandValidator : AbstractValidator<SignUpClientCommand>
{
    public SignUpClientCommandValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Email must not be empty")
            .EmailAddress().WithMessage("Email must be a valid email address")
            .MaximumLength(255).WithMessage("Email must have a maximum of 255 characters");

        RuleFor(c => c.Password)
            .NotEmpty().WithMessage("Password must not be empty")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long")
            .MaximumLength(512).WithMessage("Password must have a maximum of 512 characters");

        RuleFor(c => c.ConfirmPassword)
            .Equal(c => c.Password).WithMessage("Passwords do not match");
    }
}
