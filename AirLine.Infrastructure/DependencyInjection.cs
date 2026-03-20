using AirLine.Application.Interfaces.Repositories.Commands;
using AirLine.Application.Interfaces.Repositories.Queries;
using AirLine.Application.Interfaces.Repositories;
using AirLine.Infrastructure.Repositories.Commands;
using AirLine.Infrastructure.Repositories.Queries;
using AirLine.Infrastructure.Repositories;
using AirLine.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using AirLine.Application.Interfaces;
using AirLine.Infrastructure.Security;

namespace AirLine.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            // USER
            services.AddScoped<IUserCommandRepository, UserCommandRepository>();
            services.AddScoped<IUserQueryRepository, UserQueryRepository>();

            // USER PROFILE
            services.AddScoped<IUserProfileCommandRepository, UserProfileCommandRepository>();
            services.AddScoped<IUserProfileQueryRepository, UserProfileQueryRepository>();

            // ROLE
            services.AddScoped<IRoleCommandRepository, RoleCommandRepository>();
            services.AddScoped<IRoleQueryRepository, RoleQueryRepository>();

            // PERMISSION
            services.AddScoped<IPermissionCommandRepository, PermissionCommandRepository>();
            services.AddScoped<IPermissionQueryRepository, PermissionQueryRepository>();

            // USER ROLE
            services.AddScoped<IUserRoleCommandRepository, UserRoleCommandRepository>();
            services.AddScoped<IUserRoleQueryRepository, UserRoleQueryRepository>();

            // ROLE PERMISSION
            services.AddScoped<IRolePermissionCommandRepository, RolePermissionCommandRepository>();
            services.AddScoped<IRolePermissionQueryRepository, RolePermissionQueryRepository>();

            // REFRESH TOKEN
            services.AddScoped<IRefreshTokenCommandRepository, RefreshTokenCommandRepository>();
            services.AddScoped<IRefreshTokenQueryRepository, RefreshTokenQueryRepository>();

            // LOYALTY ACCOUNT
            services.AddScoped<ILoyaltyAccountCommandRepository, LoyaltyAccountCommandRepository>();
            services.AddScoped<ILoyaltyAccountQueryRepository, LoyaltyAccountQueryRepository>();

            // LOYALTY TIER
            services.AddScoped<ILoyaltyTierCommandRepository, LoyaltyTierCommandRepository>();
            services.AddScoped<ILoyaltyTierQueryRepository, LoyaltyTierQueryRepository>();

            // AUDIT LOG
            services.AddScoped<IAuditLogCommandRepository, AuditLogCommandRepository>();
            services.AddScoped<IAuditLogQueryRepository, AuditLogQueryRepository>();

            // UNIT OF WORK
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Helpers
            services.AddScoped<IJwtHelper, JwtHelper>();
            services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();

            return services;
        }
    }
}