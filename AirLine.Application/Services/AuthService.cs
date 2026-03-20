using AirLine.Application.DTOs;
using AirLine.Domain.Entities;
using AirLine.Application.Interfaces;
using AirLine.Application.Interfaces.Repositories;
using AirLine.Application.Interfaces.Services;
using AirLine.Application.Exceptions;

namespace AirLine.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IAccountSecurityService _accountSecurityService;
        private readonly ITokenService _tokenService;

        public AuthService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IAccountSecurityService accountSecurityService,
            ITokenService tokenService)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _accountSecurityService = accountSecurityService;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            // Query side
            var user = await _unitOfWork
                .UserQueries
                .GetByEmailAsync(dto.Email);

            if (user == null)
                throw new InvalidCredentialsException();

            // Validate account status
            _accountSecurityService.ValidateAccountStatus(user);

            var isValid = _passwordHasher.Verify(dto.Password, user.Password);

            if (!isValid)
            {
                await _accountSecurityService.HandleFailedLoginAsync(user);
                throw new InvalidCredentialsException();
            }

            await _accountSecurityService.HandleSuccessfulLoginAsync(user);

            return await _tokenService.GenerateTokensAsync(user);
        }
    }
}