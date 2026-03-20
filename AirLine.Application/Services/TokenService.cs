using AirLine.Domain.Entities;
using AirLine.Application.DTOs;
using AirLine.Application.Interfaces;
using AirLine.Application.Interfaces.Repositories;
using AirLine.Application.Interfaces.Services;
namespace AirLine.Application.Services
{
    public class TokenService : ITokenService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtHelper _jwtHelper;
        private readonly IRefreshTokenService _refreshTokenService;

        public TokenService(
            IUnitOfWork unitOfWork,
            IJwtHelper jwtHelper,
            IRefreshTokenService refreshTokenService)
        {
            _unitOfWork = unitOfWork;
            _jwtHelper = jwtHelper;
            _refreshTokenService = refreshTokenService;
        }

        public async Task<AuthResponseDto> GenerateTokensAsync(User user)
        {
            //  Query roles
            var roles = await _unitOfWork
                .UserRoleQueries
                .GetUserRolesAsync(user.Id);

            //  Query permissions
            var permissions = await _unitOfWork
                .RolePermissionQueries
                .GetPermissionsByUserIdAsync(user.Id);

            //  Generate access token
            var accessToken = _jwtHelper.GenerateToken(user, roles, permissions);

            //  Generate refresh token
            var refreshToken = await _refreshTokenService.CreateAsync(user);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }
    }
}