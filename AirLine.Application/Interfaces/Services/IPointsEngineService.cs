namespace AirLine.Application.Interfaces.Services
{
    public interface IPointsEngineService
    {
        Task<int> CalculatePoints(decimal ticketPrice, string tierName);
    }
}