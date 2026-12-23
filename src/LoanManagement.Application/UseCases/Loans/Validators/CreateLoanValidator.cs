
using FluentValidation;
using LoanManagement.Application.UseCases.Loans.Command;

namespace LoanManagement.Application.UseCases.Loans.Validators;

public class CreateLoanValidator : AbstractValidator<CreateLoan.Command>
{
    public CreateLoanValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount cannot be zero or negative")
                               .LessThanOrEqualTo(9999999.99m).WithMessage("Amount cannot exceed 9,999,999.99")
                               .Must(HaveMaxTwoDecimalPlaces).WithMessage("Amount cannot have more than 2 decimal places");

        RuleFor(x => x.TenorMonth).InclusiveBetween((byte)3, (byte)12)
                                   .WithMessage("Tenor must be between 3 and 12 months");

        RuleFor(x => x.InterestRate).GreaterThan(0).WithMessage("Interest rate cannot be zero or negative")
                                    .LessThanOrEqualTo(99.99m).WithMessage("Interest rate cannot exceed 99.99")
                                    .Must(HaveMaxTwoDecimalPlaces).WithMessage("Interest rate cannot have more than 2 decimal places");

        RuleFor(x => x.CustomerName).NotEmpty().WithMessage("Name is requird");
        RuleFor(x => x.CustomerEmail).NotEmpty().WithMessage("Email is required");

    }

    private bool HaveMaxTwoDecimalPlaces(decimal value)
    {
        return decimal.Round(value, 2) == value;
    }
}
