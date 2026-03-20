using AirLine.Domain.Entities;
using AirLine.Application.DTOs;
namespace AirLine.Application.Interfaces.Services
{
    public interface ITokenService
    {
        Task<AuthResponseDto> GenerateTokensAsync(User user);
    }
}