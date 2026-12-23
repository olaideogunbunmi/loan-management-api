namespace LoanManagement.Core.Constants;

public static class AppRoles
{
    public const string Admin = nameof(Admin);
    public const string Operations = nameof(Operations);
    public const string Risk = nameof(Risk);
    public const string Sales = nameof(Sales);

    //public static readonly IReadOnlyList<string> All = [Admin, Operations, Risk, Sales];

    //public static readonly IReadOnlySet<string> All = new HashSet<string> { Admin, Operations, Risk, Sales };

    public static IReadOnlyList<string> All 
    {
        get
        {
            // Get the blueprint of Roles class
            var roleType = typeof(AppRoles);

            // Get all public static fields
            var fields = roleType.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

            var result = new List<string>();

            foreach( var field in fields)
            {
                if(field.IsLiteral && !field.IsInitOnly && field.FieldType == typeof(string))
                {
                    result.Add((string)field.GetValue(null)!);
                }
            }

            return result;
        }
    }

    public static bool IsValid(string? roleName) => !string.IsNullOrWhiteSpace(roleName) && All.Contains(roleName.Trim(), StringComparer.OrdinalIgnoreCase);   
    public static string? Normalize(string roleName) => All.First(r => r.Equals(roleName.Trim(), StringComparison.OrdinalIgnoreCase));
    
}
