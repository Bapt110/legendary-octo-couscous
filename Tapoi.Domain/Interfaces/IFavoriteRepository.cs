using Tapoi.Domain.Entities;

namespace Tapoi.Domain.Interfaces;

public interface IFavoriteRepository
{
    Task<IEnumerable<Favorite>> GetByUserIdAsync(Guid userId);
    Task<bool> ExistsAsync(Guid userId, Guid tripId);
    Task<Favorite> AddAsync(Favorite favorite);
    Task DeleteAsync(Guid userId, Guid tripId);
}

