namespace AirLine.Application.Interfaces
{
    public interface IUserContext
    {
        Guid UserId { get; }
        string Email { get; }
        string IPAddress { get; }
        bool IsAuthenticated { get; }
    }
}