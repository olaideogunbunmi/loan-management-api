using FluentValidation;
using LoanManagement.Application.UseCases.Auth.Login.Command;

namespace LoanManagement.Application.UseCases.Auth.Validators;

public class LoginUserValidator : AbstractValidator<LoginUser.Command>
{
    public LoginUserValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required").EmailAddress().WithMessage("A valid email address is required.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required").MinimumLength(6).WithMessage("Password must be at least 6 characters.");
    }
}
