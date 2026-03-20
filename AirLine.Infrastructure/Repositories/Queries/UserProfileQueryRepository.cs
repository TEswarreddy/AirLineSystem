using Microsoft.EntityFrameworkCore;
using AirLine.Domain.Entities;
using AirLine.Infrastructure.Database;
using AirLine.Application.Interfaces.Repositories.Queries;
namespace AirLine.Infrastructure.Repositories.Queries
{
    public class UserProfileQueryRepository : IUserProfileQueryRepository
    {
        private readonly AppDbContext _context;

        public UserProfileQueryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserProfile?> GetByIdAsync(Guid id)
        {
            return await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<UserProfile>> GetAllAsync()
        {
            return await _context.UserProfiles
                .OrderByDescending(p => p.LastUpdated)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<UserProfile?> GetUserProfileAsync(Guid userId)
        {
            return await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }
    }
}