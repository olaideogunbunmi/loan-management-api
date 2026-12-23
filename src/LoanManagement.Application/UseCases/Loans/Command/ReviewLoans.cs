using LoanManagement.Application.Abstractions;
using LoanManagement.Application.Common;
using LoanManagement.Core.Entities;
using MediatR;

namespace LoanManagement.Application.UseCases.Loans.Command;

public static class ReviewLoans
{
    public record Command() : IRequest<Response<List<Guid>>>;
    public class Handler : IRequestHandler<Command, Response<List<Guid>>>
    {
        private readonly IRepository<Loan> _loanRepository;
        private readonly IUnitOfWork _unitOfWork;
        public Handler(IRepository<Loan> loanRepository, IUnitOfWork unitOfWork)
        {
            _loanRepository = loanRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<List<Guid>>> Handle(Command request, CancellationToken cancellationToken)
        {
            var pendingLoans = await _loanRepository.GetAllAsync(loan => loan.Status == LoanStatus.Pending, cancellationToken);

            if (!pendingLoans.Any())
            {
                return new Response<List<Guid>>(true, "No loan on pending queue");
            }

            decimal minimumAmount = 10000M;
            byte minimumTenor = 3;
            List<Guid> capturedLoanIds = [];

            foreach (var loan in pendingLoans)
            {
                loan.Status = loan.LoanAmount < minimumAmount ||
                              loan.TenorMonth < minimumTenor
                    ? LoanStatus.Rejected
                    : LoanStatus.Captured;

                if (loan.Status == LoanStatus.Captured)
                    capturedLoanIds.Add(loan.LoanId);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Response<List<Guid>>(true, "Loans reviewed", capturedLoanIds);
        }
    }
}
