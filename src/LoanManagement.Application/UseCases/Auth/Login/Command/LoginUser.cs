using LoanManagement.Application.Abstractions;
using LoanManagement.Application.Common;
using LoanManagement.Core.Entities;
using MediatR;

namespace LoanManagement.Application.UseCases.Auth.Login.Command;

public static class LoginUser
{
    public record Command(string Email, string Password) : IRequest<Response<string>>;
    public class Handler : IRequestHandler<Command, Response<string>>
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly ITokenService _jwtToken;

        public Handler(IRepository<User> userRepository, IRepository<Role> roleRepository, ITokenService jwtToken)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _jwtToken = jwtToken;
        }

        public async Task<Response<string>> Handle(Command request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetAsync(user => user.Email == request.Email && user.Password == request.Password, cancellationToken); 

            if (user == null)
            {
                return new Response<string>(false, "User not found");
            }

            var role = await _roleRepository.GetAsync(role => role.RoleId == user.RoleId, cancellationToken);

            string token = _jwtToken.JwtTokenGeneration(user, role);

            return new Response<string>(true, "Successful", token );
        }
    }
}
