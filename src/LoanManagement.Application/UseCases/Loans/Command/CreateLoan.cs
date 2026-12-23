using LoanManagement.Application.Abstractions;
using LoanManagement.Application.Common;
using LoanManagement.Core.Entities;
using MediatR;

namespace LoanManagement.Application.UseCases.Loans.Command;

public static class CreateLoan
{
    public record Command(decimal Amount, byte TenorMonth, decimal InterestRate, string CustomerName, string CustomerEmail) : IRequest<Response<Guid>>;
    public class Handler : IRequestHandler<Command, Response<Guid>>
    {
        private readonly IRepository<Loan> _loanRepository;
        private readonly ICurrentUserService _currentUser;
        private readonly IUnitOfWork _unitOfWork;
        public Handler(IRepository<Loan> loanRepository, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
        {
            _loanRepository = loanRepository;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<Guid>> Handle(Command request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            var loan = new Loan
            {
                LoanAmount = request.Amount,
                TenorMonth = request.TenorMonth,
                InterestRate = request.InterestRate,
                Status = LoanStatus.Pending,
                CustomerName = request.CustomerName,
                CustomerEmail = request.CustomerEmail,
                SalesOfficerId = userId
            };

            await _loanRepository.CreateAsync(loan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Response<Guid>(true, "Loan Created", loan.LoanId);
        }
    }
}
