using Microsoft.EntityFrameworkCore;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;
using Tapoi.Infrastructure.Data;

namespace Tapoi.Infrastructure.Repositories;

public class RecommendationRepository : IRecommendationRepository
{
    private readonly AppDbContext _context;

    public RecommendationRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Recommendation>> GetByUserIdAsync(Guid userId, int limit) =>
        await _context.Recommendations
            .Include(r => r.Trip)
            .Where(r => r.UserId == userId && (r.ExpiresAt == null || r.ExpiresAt > DateTime.UtcNow))
            .OrderByDescending(r => r.CreatedAt)
            .Take(limit)
            .ToListAsync();
}

