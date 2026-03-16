using Microsoft.EntityFrameworkCore;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;
using Tapoi.Infrastructure.Data;

namespace Tapoi.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context) => _context = context;

    public async Task<(IEnumerable<Review> Items, int TotalCount)> GetPagedByTargetUserAsync(Guid targetUserId, int page, int pageSize)
    {
        var q = _context.Reviews
            .Include(r => r.Reviewer)
            .Where(r => r.TargetUserId == targetUserId)
            .OrderByDescending(r => r.CreatedAt);

        var totalCount = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }

    public async Task<(IEnumerable<Review> Items, int TotalCount)> GetPagedByTripAsync(Guid tripId, int page, int pageSize)
    {
        var q = _context.Reviews
            .Include(r => r.Reviewer)
            .Where(r => r.TripId == tripId)
            .OrderByDescending(r => r.CreatedAt);

        var totalCount = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items, totalCount);
    }

    public async Task<double> GetAverageRatingAsync(Guid targetUserId)
    {
        var reviews = _context.Reviews.Where(r => r.TargetUserId == targetUserId);
        if (!await reviews.AnyAsync()) return 0;
        return await reviews.AverageAsync(r => r.Rating);
    }

    public async Task<int> GetReviewCountAsync(Guid targetUserId) =>
        await _context.Reviews.CountAsync(r => r.TargetUserId == targetUserId);

    public async Task<Review> AddAsync(Review review)
    {
        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
        return review;
    }
}

