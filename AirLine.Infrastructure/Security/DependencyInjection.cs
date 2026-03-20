using Microsoft.AspNetCore.Authorization;
using AirLine.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using AirLine.Infrastructure.Authorization;

namespace AirLine.Infrastructure.Security;

public static class DependencyInjection
{
    public static IServiceCollection AddSecurity(
        this IServiceCollection services)
    {
        // User Context
        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();

        // Authorization
        services.AddAuthorization();

        services.AddScoped<IAuthorizationHandler, PermissionHandler>();
        services.AddSingleton<IAuthorizationPolicyProvider,DynamicPermissionPolicyProvider>();

        // JWT + Password
        services.AddScoped<IJwtHelper, JwtHelper>();
        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();

        return services;
    }
}