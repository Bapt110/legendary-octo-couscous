using Microsoft.EntityFrameworkCore;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;
using Tapoi.Infrastructure.Data;

namespace Tapoi.Infrastructure.Repositories;

public class FavoriteRepository : IFavoriteRepository
{
    private readonly AppDbContext _context;

    public FavoriteRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Favorite>> GetByUserIdAsync(Guid userId) =>
        await _context.Favorites
            .Include(f => f.Trip)
            .Where(f => f.UserId == userId && f.Trip.IsActive)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

    public async Task<bool> ExistsAsync(Guid userId, Guid tripId) =>
        await _context.Favorites.AnyAsync(f => f.UserId == userId && f.TripId == tripId);

    public async Task<Favorite> AddAsync(Favorite favorite)
    {
        _context.Favorites.Add(favorite);
        await _context.SaveChangesAsync();
        return favorite;
    }

    public async Task DeleteAsync(Guid userId, Guid tripId)
    {
        var favorite = await _context.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.TripId == tripId);
        if (favorite is not null)
        {
            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
        }
    }
}

