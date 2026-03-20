using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces
{
    public interface IJwtHelper
    {
        string GenerateToken(
            User user,
            List<string> roles,
            List<string> permissions);
    }
}