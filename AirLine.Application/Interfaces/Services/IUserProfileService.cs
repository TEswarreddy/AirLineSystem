using AirLine.Application.DTOs;
namespace AirLine.Application.Interfaces.Services
{
    public interface IUserProfileService
    {
        Task UpdateProfileAsync(Guid userId, UpdateProfileDto dto);
    }
}