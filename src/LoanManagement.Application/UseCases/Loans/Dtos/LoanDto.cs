using LoanManagement.Core.Entities;

namespace LoanManagement.Application.UseCases.Loans.Dtos;
public record LoanDto(Guid LoanId, decimal LoanAmount, byte TenorMonth, decimal InterestRate, string Status, string CustomerName, string CustomerEmail);
