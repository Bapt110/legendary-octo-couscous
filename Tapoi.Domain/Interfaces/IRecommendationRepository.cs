using Tapoi.Domain.Entities;

namespace Tapoi.Domain.Interfaces;

public interface IRecommendationRepository
{
    Task<IEnumerable<Recommendation>> GetByUserIdAsync(Guid userId, int limit);
}

