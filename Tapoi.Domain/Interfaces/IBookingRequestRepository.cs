using Tapoi.Domain.Entities;
using Tapoi.Domain.Enums;

namespace Tapoi.Domain.Interfaces;

public interface IBookingRequestRepository
{
    Task<BookingRequest?> GetByIdAsync(Guid id);
    Task<IEnumerable<BookingRequest>> GetByTripIdAsync(Guid tripId);
    Task<IEnumerable<BookingRequest>> GetByUserIdAsync(Guid userId);
    Task<bool> ExistsPendingAsync(Guid tripId, Guid userId);
    Task<bool> HasAcceptedBookingAsync(Guid tripId, Guid userId);
    Task<BookingRequest> AddAsync(BookingRequest request);
    Task UpdateAsync(BookingRequest request);
    Task DeleteAsync(BookingRequest request);
}

