using LoanManagement.Application.Abstractions;
using LoanManagement.Application.Common;
using LoanManagement.Core.Entities;
using MediatR;

namespace LoanManagement.Application.UseCases.Loans.Command;

public static class CaptureLoans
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
            var capturedLoans = await _loanRepository.GetAllAsync(loan => loan.Status == LoanStatus.Captured, cancellationToken);

            if (!capturedLoans.Any())
            {
                return new Response<List<Guid>>(true, "No loan on Captured queue");
            }

            List<Guid> approvedLoansId = [];

            foreach (var loan in capturedLoans)
            {
                loan.Status = LoanStatus.Approved;
                approvedLoansId.Add(loan.LoanId);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Response<List<Guid>>(true, "Loans approved", approvedLoansId);
        }
    }
}
