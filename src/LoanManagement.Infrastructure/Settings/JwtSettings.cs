
namespace LoanManagement.Infrastructure.Settings;

public class JwtSettings
{
    public const string CONFIG_SECTION = "Jwt";
    public string Key { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
}
