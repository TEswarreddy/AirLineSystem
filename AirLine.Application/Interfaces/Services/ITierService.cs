namespace AirLine.Application.Interfaces.Services
{
    public interface ITierService
    {
        Task<string> DetermineTier(decimal totalSpent, int totalFlights);
        
    }
}