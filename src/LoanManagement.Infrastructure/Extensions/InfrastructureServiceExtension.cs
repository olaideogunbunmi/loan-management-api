using LoanManagement.Application.Abstractions;
using LoanManagement.Infrastructure.Persistence;
using LoanManagement.Infrastructure.Repositories;
using LoanManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace LoanManagement.Infrastructure.Extensions;

public static class InfrastructureServiceExtension
{
    public static IServiceCollection AddInfrastructureService (this IServiceCollection services, IConfiguration configuration)
    {
        //Calls Auth from inside here
        services.AddAuthenticationService(configuration);

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
        });


        //for intercepting logged in user jwt
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    public static async Task SyncRolesAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbcontext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        //compare AppRole vs DB
        await RoleSyncService.SyncRolesToDbAsync(dbcontext);
    }
}