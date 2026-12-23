using LoanManagement.Application.Common;
using LoanManagement.Core.Entities;
using MediatR;
using LoanManagement.Application.Abstractions;

namespace LoanManagement.Application.UseCases.Roles.Queries;

public static class GetRoles
{
    public record Query() : IRequest<Response<List<string>>>;
    public class Handler : IRequestHandler<Query, Response<List<string>>>
    {
        private readonly IRepository<Role> _roleRepository;
        public Handler(IRepository<Role> roleRepository)
        {
            _roleRepository = roleRepository;
        }
        public async Task<Response<List<string>>> Handle(Query request, CancellationToken cancellationToken)
        {
            var rolesFromDB = await _roleRepository.GetAllAsync(cancellationToken);

            var roles = rolesFromDB.Select(role => role.RoleName).ToList();

            return new Response<List<string>>(true, "Roles retreived", roles);
        }
    }
}
