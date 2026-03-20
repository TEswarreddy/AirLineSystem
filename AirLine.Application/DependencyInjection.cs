using Microsoft.Extensions.DependencyInjection;
using AirLine.Application.Interfaces.Services;
using AirLine.Application.Services;
using  AirLine.Application.Services.LoyaltyServices;

namespace AirLine.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            // Services DI
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserProfileService, UserProfileService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IRoleService, RoleService>();

            services.AddScoped<ILoyaltyService, LoyaltyService>();
            services.AddScoped<ILoyaltyAccountService, LoyaltyAccountService>();
            services.AddScoped<IPointsEngineService, PointsEngineService>();
            services.AddScoped<IRedemptionService, RedemptionService>();
            services.AddScoped<ITierService, TierService>();

            services.AddScoped<IAuditService, AuditService>();
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAccountSecurityService, AccountSecurityService>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.AddScoped<IUserRoleService, UserRoleService>();
            services.AddScoped<IRolePermissionService, RolePermissionService>();

            return services;
        }
    }
}