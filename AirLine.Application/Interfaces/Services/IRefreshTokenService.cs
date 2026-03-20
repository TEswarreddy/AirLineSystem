using AirLine.Domain.Entities;
using AirLine.Application.DTOs;
namespace AirLine.Application.Interfaces.Services
{
    public interface IRefreshTokenService
    {
        Task<string> CreateAsync(User user);
        Task<AuthResponseDto> RefreshAsync(string token);
    }
}