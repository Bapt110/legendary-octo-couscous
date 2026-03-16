using Microsoft.EntityFrameworkCore;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;
using Tapoi.Infrastructure.Data;

namespace Tapoi.Infrastructure.Repositories;

public class TripRepository : ITripRepository
{
    private readonly AppDbContext _context;

    public TripRepository(AppDbContext context) => _context = context;

    public async Task<Trip?> GetByIdAsync(Guid id) =>
        await _context.Trips.FirstOrDefaultAsync(t => t.Id == id && t.IsActive);

    public async Task<Trip?> GetByIdWithDetailsAsync(Guid id) =>
        await _context.Trips
            .Include(t => t.Organizer).ThenInclude(o => o.Interests)
            .Include(t => t.ProgramItems)
            .FirstOrDefaultAsync(t => t.Id == id && t.IsActive);

    public async Task<(IEnumerable<Trip> Items, int TotalCount)> SearchAsync(
        string? query, string? arrivalCity, decimal? minPrice, decimal? maxPrice,
        DateOnly? startDate, DateOnly? endDate, string? sortBy, int page, int pageSize)
    {
        var q = _context.Trips.Where(t => t.IsActive).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var lower = query.ToLower();
            q = q.Where(t =>
                t.Title.ToLower().Contains(lower) ||
                t.ArrivalCity.ToLower().Contains(lower) ||
                (t.Description != null && t.Description.ToLower().Contains(lower)));
        }

        if (!string.IsNullOrWhiteSpace(arrivalCity))
            q = q.Where(t => t.ArrivalCity.ToLower() == arrivalCity.ToLower());

        if (minPrice.HasValue)
            q = q.Where(t => t.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            q = q.Where(t => t.Price <= maxPrice.Value);

        if (startDate.HasValue)
            q = q.Where(t => t.StartDate >= startDate.Value);

        if (endDate.HasValue)
            q = q.Where(t => t.EndDate <= endDate.Value);

        var totalCount = await q.CountAsync();

        q = sortBy?.ToLower() switch
        {
            "price" => q.OrderBy(t => t.Price),
            "date" => q.OrderBy(t => t.StartDate),
            _ => q.OrderByDescending(t => t.CreatedAt)
        };

        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return (items, totalCount);
    }

    public async Task<Trip?> GetFeaturedAsync() =>
        await _context.Trips
            .Where(t => t.IsActive && t.AvailableSpots > 0)
            .OrderByDescending(t => t.CreatedAt)
            .FirstOrDefaultAsync();

    public async Task<IEnumerable<Trip>> GetByOrganizerIdAsync(Guid organizerId) =>
        await _context.Trips
            .Where(t => t.OrganizerId == organizerId && t.IsActive)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

    public async Task<Trip> AddAsync(Trip trip)
    {
        _context.Trips.Add(trip);
        await _context.SaveChangesAsync();
        return trip;
    }

    public async Task UpdateAsync(Trip trip)
    {
        _context.Trips.Update(trip);
        await _context.SaveChangesAsync();
    }
}

