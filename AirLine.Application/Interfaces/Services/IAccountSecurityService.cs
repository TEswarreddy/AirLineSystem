using AirLine.Domain.Entities;
namespace AirLine.Application.Interfaces.Services
{
    public interface IAccountSecurityService
    {
        public void ValidateAccountStatus(User user);
        Task HandleFailedLoginAsync(User user);
        Task HandleSuccessfulLoginAsync(User user);
    }
}