using LoanManagement.Core.Constants;
using LoanManagement.Core.Entities;
using LoanManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infrastructure.Services;

public static class RoleSyncService
{
    public static async Task SyncRolesToDbAsync(ApplicationDbContext context)
    {
        var existingDbRoles = await context.Roles.Select(r => r.RoleName).ToListAsync();

        var missingRoles = AppRoles.All
            .Where(appRole => !existingDbRoles.Contains(appRole, StringComparer.OrdinalIgnoreCase))
            .Select(appRole => new Role { RoleName = appRole }).ToList();
        
        if (missingRoles.Any())
        {
            await context.Roles.AddRangeAsync(missingRoles);
            await context.SaveChangesAsync(); //use UnitOfWork
        }


        //there will be issue. if I add role in AppRole, on seeding in DB will it create GUID with EF core
    } 
}
