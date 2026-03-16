using Tapoi.Domain.Entities;

namespace Tapoi.Domain.Interfaces;

public interface IRecentSearchRepository
{
    Task<IEnumerable<RecentSearch>> GetByUserIdAsync(Guid userId);
    Task<RecentSearch> AddAsync(RecentSearch recentSearch);
    Task ClearByUserIdAsync(Guid userId);
}

