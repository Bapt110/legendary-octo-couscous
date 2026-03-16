using Microsoft.EntityFrameworkCore;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Enums;
using Tapoi.Domain.Interfaces;
using Tapoi.Infrastructure.Data;

namespace Tapoi.Infrastructure.Repositories;

public class BookingRequestRepository : IBookingRequestRepository
{
    private readonly AppDbContext _context;

    public BookingRequestRepository(AppDbContext context) => _context = context;

    public async Task<BookingRequest?> GetByIdAsync(Guid id) =>
        await _context.BookingRequests
            .Include(b => b.Trip)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<BookingRequest>> GetByTripIdAsync(Guid tripId) =>
        await _context.BookingRequests
            .Include(b => b.User)
            .Include(b => b.Trip)
            .Where(b => b.TripId == tripId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<BookingRequest>> GetByUserIdAsync(Guid userId) =>
        await _context.BookingRequests
            .Include(b => b.Trip)
            .Include(b => b.User)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public async Task<bool> ExistsPendingAsync(Guid tripId, Guid userId) =>
        await _context.BookingRequests
            .AnyAsync(b => b.TripId == tripId && b.UserId == userId && b.Status == BookingStatus.Pending);

    public async Task<bool> HasAcceptedBookingAsync(Guid tripId, Guid userId) =>
        await _context.BookingRequests
            .AnyAsync(b => b.TripId == tripId && b.UserId == userId && b.Status == BookingStatus.Accepted);

    public async Task<BookingRequest> AddAsync(BookingRequest request)
    {
        _context.BookingRequests.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task UpdateAsync(BookingRequest request)
    {
        _context.BookingRequests.Update(request);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(BookingRequest request)
    {
        _context.BookingRequests.Remove(request);
        await _context.SaveChangesAsync();
    }
}

