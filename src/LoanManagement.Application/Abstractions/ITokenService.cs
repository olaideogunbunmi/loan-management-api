using LoanManagement.Core.Entities;

namespace LoanManagement.Application.Abstractions;

public interface ITokenService
{
    string JwtTokenGeneration(User user, Role role);
}
