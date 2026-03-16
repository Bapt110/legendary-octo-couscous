using MediatR;
using Tapoi.Application.Common.Exceptions;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Enums;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.BookingRequests.Commands;

// --- Send Booking Request ---
public record SendBookingRequestCommand(Guid TripId, Guid UserId, string? Message) : IRequest<Guid>;

public class SendBookingRequestCommandHandler : IRequestHandler<SendBookingRequestCommand, Guid>
{
    private readonly IBookingRequestRepository _bookingRepo;
    private readonly ITripRepository _tripRepo;

    public SendBookingRequestCommandHandler(IBookingRequestRepository bookingRepo, ITripRepository tripRepo)
    {
        _bookingRepo = bookingRepo;
        _tripRepo = tripRepo;
    }

    public async Task<Guid> Handle(SendBookingRequestCommand request, CancellationToken cancellationToken)
    {
        var trip = await _tripRepo.GetByIdAsync(request.TripId)
            ?? throw new NotFoundException(nameof(Trip), request.TripId);

        if (trip.AvailableSpots <= 0)
            throw new BadRequestException("No available spots for this trip.");

        if (await _bookingRepo.ExistsPendingAsync(request.TripId, request.UserId))
            throw new ConflictException("You already have a pending request for this trip.");

        var bookingRequest = new BookingRequest
        {
            Id = Guid.NewGuid(),
            TripId = request.TripId,
            UserId = request.UserId,
            Status = BookingStatus.Pending,
            Message = request.Message,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _bookingRepo.AddAsync(bookingRequest);
        return bookingRequest.Id;
    }
}

// --- Accept Booking Request ---
public record AcceptBookingRequestCommand(Guid RequestId, Guid OrganizerId) : IRequest<Unit>;

public class AcceptBookingRequestCommandHandler : IRequestHandler<AcceptBookingRequestCommand, Unit>
{
    private readonly IBookingRequestRepository _bookingRepo;
    private readonly ITripRepository _tripRepo;

    public AcceptBookingRequestCommandHandler(IBookingRequestRepository bookingRepo, ITripRepository tripRepo)
    {
        _bookingRepo = bookingRepo;
        _tripRepo = tripRepo;
    }

    public async Task<Unit> Handle(AcceptBookingRequestCommand request, CancellationToken cancellationToken)
    {
        var booking = await _bookingRepo.GetByIdAsync(request.RequestId)
            ?? throw new NotFoundException(nameof(BookingRequest), request.RequestId);

        var trip = await _tripRepo.GetByIdAsync(booking.TripId)
            ?? throw new NotFoundException(nameof(Trip), booking.TripId);

        if (trip.OrganizerId != request.OrganizerId)
            throw new ForbiddenException();

        if (trip.AvailableSpots <= 0)
            throw new BadRequestException("No available spots left.");

        booking.Status = BookingStatus.Accepted;
        booking.UpdatedAt = DateTime.UtcNow;
        await _bookingRepo.UpdateAsync(booking);

        trip.AvailableSpots--;
        trip.UpdatedAt = DateTime.UtcNow;
        await _tripRepo.UpdateAsync(trip);

        return Unit.Value;
    }
}

// --- Reject Booking Request ---
public record RejectBookingRequestCommand(Guid RequestId, Guid OrganizerId) : IRequest<Unit>;

public class RejectBookingRequestCommandHandler : IRequestHandler<RejectBookingRequestCommand, Unit>
{
    private readonly IBookingRequestRepository _bookingRepo;
    private readonly ITripRepository _tripRepo;

    public RejectBookingRequestCommandHandler(IBookingRequestRepository bookingRepo, ITripRepository tripRepo)
    {
        _bookingRepo = bookingRepo;
        _tripRepo = tripRepo;
    }

    public async Task<Unit> Handle(RejectBookingRequestCommand request, CancellationToken cancellationToken)
    {
        var booking = await _bookingRepo.GetByIdAsync(request.RequestId)
            ?? throw new NotFoundException(nameof(BookingRequest), request.RequestId);

        var trip = await _tripRepo.GetByIdAsync(booking.TripId)
            ?? throw new NotFoundException(nameof(Trip), booking.TripId);

        if (trip.OrganizerId != request.OrganizerId)
            throw new ForbiddenException();

        booking.Status = BookingStatus.Rejected;
        booking.UpdatedAt = DateTime.UtcNow;
        await _bookingRepo.UpdateAsync(booking);

        return Unit.Value;
    }
}

// --- Cancel Booking Request ---
public record CancelBookingRequestCommand(Guid RequestId, Guid UserId) : IRequest<Unit>;

public class CancelBookingRequestCommandHandler : IRequestHandler<CancelBookingRequestCommand, Unit>
{
    private readonly IBookingRequestRepository _bookingRepo;

    public CancelBookingRequestCommandHandler(IBookingRequestRepository bookingRepo) => _bookingRepo = bookingRepo;

    public async Task<Unit> Handle(CancelBookingRequestCommand request, CancellationToken cancellationToken)
    {
        var booking = await _bookingRepo.GetByIdAsync(request.RequestId)
            ?? throw new NotFoundException(nameof(BookingRequest), request.RequestId);

        if (booking.UserId != request.UserId)
            throw new ForbiddenException();

        await _bookingRepo.DeleteAsync(booking);
        return Unit.Value;
    }
}

