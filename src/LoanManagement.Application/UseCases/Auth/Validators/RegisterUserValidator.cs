
using FluentValidation;
using LoanManagement.Application.UseCases.Auth.Register.Command;

namespace LoanManagement.Application.UseCases.Auth.Validators;

public class RegisterUserValidator : AbstractValidator<RegisterUser.Command>
{
    public RegisterUserValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required.").EmailAddress().WithMessage("A valid email address is required.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.").MinimumLength(6).WithMessage("Password must be at least 6 characters."); ;
        RuleFor(x => x.Role).NotEmpty().WithMessage("Role is required");
    }
}
