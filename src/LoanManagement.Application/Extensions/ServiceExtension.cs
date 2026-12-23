using FluentValidation;
using LoanManagement.Application.Common.Behaviors;
using LoanManagement.Core.Constants;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace LoanManagement.Application.Extensions;

public static class ServiceExtension
{
    public static IServiceCollection AddApplicationService (this IServiceCollection services)
    {
        //Register MediatR handlers
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ServiceExtension).Assembly));

        //Register all FluentValidation validators
        services.AddValidatorsFromAssembly(typeof(ServiceExtension).Assembly);

        //register validation pipeline 
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Register authorization policies
        services.AddAuthorizationCore(options =>
        {
            options.AddPolicy(AppPolicies.CanCreateLoan, policy =>
            {
                policy.RequireRole(AppRoles.Sales, AppRoles.Admin);
            });

            options.AddPolicy(AppPolicies.CanReviewLoan, policy =>
            {
                policy.RequireRole(AppRoles.Risk, AppRoles.Admin);
            });

            options.AddPolicy(AppPolicies.CanApproveLoan, policy =>
            {
                policy.RequireRole(AppRoles.Operations, AppRoles.Admin);
            });

            options.AddPolicy(AppPolicies.CanViewLoans, policy =>
            {
                policy.RequireRole(AppRoles.Admin);
            });
            
        });

        return services;
    }
}
