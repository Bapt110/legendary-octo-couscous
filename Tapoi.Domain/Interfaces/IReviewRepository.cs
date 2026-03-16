using Tapoi.Domain.Entities;

namespace Tapoi.Domain.Interfaces;

public interface IReviewRepository
{
    Task<(IEnumerable<Review> Items, int TotalCount)> GetPagedByTargetUserAsync(Guid targetUserId, int page, int pageSize);
    Task<(IEnumerable<Review> Items, int TotalCount)> GetPagedByTripAsync(Guid tripId, int page, int pageSize);
    Task<double> GetAverageRatingAsync(Guid targetUserId);
    Task<int> GetReviewCountAsync(Guid targetUserId);
    Task<Review> AddAsync(Review review);
}

