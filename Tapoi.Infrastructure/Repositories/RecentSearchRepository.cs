using Microsoft.EntityFrameworkCore;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;
using Tapoi.Infrastructure.Data;

namespace Tapoi.Infrastructure.Repositories;

public class RecentSearchRepository : IRecentSearchRepository
{
    private readonly AppDbContext _context;

    public RecentSearchRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<RecentSearch>> GetByUserIdAsync(Guid userId) =>
        await _context.RecentSearches
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.SearchedAt)
            .Take(20)
            .ToListAsync();

    public async Task<RecentSearch> AddAsync(RecentSearch recentSearch)
    {
        _context.RecentSearches.Add(recentSearch);
        await _context.SaveChangesAsync();
        return recentSearch;
    }

    public async Task ClearByUserIdAsync(Guid userId)
    {
        var searches = await _context.RecentSearches.Where(r => r.UserId == userId).ToListAsync();
        _context.RecentSearches.RemoveRange(searches);
        await _context.SaveChangesAsync();
    }
}

