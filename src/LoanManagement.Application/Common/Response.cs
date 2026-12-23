
namespace LoanManagement.Application.Common;
public record Response<T>(bool Sucess, string? Message = null, T? Data = default);

