using LoanManagement.Application.Abstractions;
using LoanManagement.Application.Common;
using LoanManagement.Core.Entities;
using MediatR;

namespace LoanManagement.Application.UseCases.Auth.Register.Command;

public static class RegisterUser
{
    public record Command(string Name, string Email, string Password, string PhoneNumber, string Role) : IRequest<Response<string>>;
    public class Handler : IRequestHandler<Command, Response<string>>
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IUnitOfWork _unitOfWork;
        public Handler(IRepository<User> userRepository, IRepository<Role> roleRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Response<string>> Handle(Command request, CancellationToken cancellationToken)
        {
            //I suppose the validator should have done the check for null
            var role = await _roleRepository.GetAsync(r => r.RoleName == request.Role, cancellationToken);

            if (role == null)
            {
                return new Response<string>(false, "Role does not exist");
            }

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Password = request.Password,
                PhoneNumber = request.PhoneNumber,
                RoleId = role.RoleId

            };

            await _userRepository.CreateAsync(user, cancellationToken); //implement try catch here and logging
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new Response<string>(true, "User register successfully", request.Email);
        }
    }
}
