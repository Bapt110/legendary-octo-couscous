using Tapoi.Domain.Entities;

namespace Tapoi.Domain.Interfaces;

public interface ITripRepository
{
    Task<Trip?> GetByIdAsync(Guid id);
    Task<Trip?> GetByIdWithDetailsAsync(Guid id);
    Task<(IEnumerable<Trip> Items, int TotalCount)> SearchAsync(
        string? query, string? arrivalCity, decimal? minPrice, decimal? maxPrice,
        DateOnly? startDate, DateOnly? endDate, string? sortBy, int page, int pageSize);
    Task<Trip?> GetFeaturedAsync();
    Task<IEnumerable<Trip>> GetByOrganizerIdAsync(Guid organizerId);
    Task<Trip> AddAsync(Trip trip);
    Task UpdateAsync(Trip trip);
}

