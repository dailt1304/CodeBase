using FluentValidation;
using Vivu.Domain.Entities;

namespace Vivu.Application.UseCases.Users.Commands.CreateUser
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(255);

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter")
                .Matches(@"[0-9]").WithMessage("Password must contain at least one number");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required")
                .MaximumLength(100);

            RuleFor(x => x.Phone)
                .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Invalid phone number")
                .When(x => !string.IsNullOrEmpty(x.Phone));

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("Role is required")
                .Must(r =>
                {
                    var role = r?.Trim().ToUpper();
                    return role == Role.Names.Admin || role == Role.Names.Moderator;
                })
                .WithMessage($"Role must be '{Role.Names.Admin}' or '{Role.Names.Moderator}'");
        }
    }
}

