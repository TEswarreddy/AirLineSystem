namespace AirLine.Application.Interfaces.Repositories.Queries
{
    public interface IQueryRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<List<T>> GetAllAsync();
    }
}