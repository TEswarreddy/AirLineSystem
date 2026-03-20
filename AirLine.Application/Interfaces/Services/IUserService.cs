using AirLine.Application.DTOs;
namespace AirLine.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task RegisterAsync(RegisterDto dto);
    }
}