using LoanManagement.Application.Common;
using LoanManagement.Application.UseCases.Loans.Dtos;
using LoanManagement.Core.Entities;
using LoanManagement.Application.Abstractions;
using MediatR;

namespace LoanManagement.Application.UseCases.Loans.Queries;

public static class GetLoans
{
    public record Query() : IRequest<Response<List<LoanDto>>>;
    public class Handler : IRequestHandler<Query, Response<List<LoanDto>>>
    {
        private readonly IRepository<Loan> _loanRepository;
        public Handler(IRepository<Loan> loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<Response<List<LoanDto>>> Handle(Query request, CancellationToken cancellationToken)
        {
            var loansfromDb = await _loanRepository.GetAllAsync(cancellationToken);

            var loanDtos = loansfromDb.Select(loan => new LoanDto(loan.LoanId, loan.LoanAmount, loan.TenorMonth, loan.InterestRate, loan.Status.ToString(), loan.CustomerName, loan.CustomerEmail)).ToList();

            return new Response<List<LoanDto>>(true, "Loans retreived successfully", loanDtos);
        }
    }
}
