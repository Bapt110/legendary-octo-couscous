using AutoMapper;
using MediatR;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.BookingRequests.Queries;

// --- Get Booking Requests By Trip ---
public record GetBookingRequestsByTripQuery(Guid TripId, Guid OrganizerId) : IRequest<IEnumerable<BookingRequestDto>>;

public class GetBookingRequestsByTripQueryHandler : IRequestHandler<GetBookingRequestsByTripQuery, IEnumerable<BookingRequestDto>>
{
    private readonly IBookingRequestRepository _bookingRepo;
    private readonly ITripRepository _tripRepo;
    private readonly IMapper _mapper;

    public GetBookingRequestsByTripQueryHandler(IBookingRequestRepository bookingRepo, ITripRepository tripRepo, IMapper mapper)
    {
        _bookingRepo = bookingRepo;
        _tripRepo = tripRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BookingRequestDto>> Handle(GetBookingRequestsByTripQuery request, CancellationToken cancellationToken)
    {
        var trip = await _tripRepo.GetByIdAsync(request.TripId)
            ?? throw new Application.Common.Exceptions.NotFoundException(nameof(Domain.Entities.Trip), request.TripId);

        if (trip.OrganizerId != request.OrganizerId)
            throw new Application.Common.Exceptions.ForbiddenException();

        var bookings = await _bookingRepo.GetByTripIdAsync(request.TripId);
        return _mapper.Map<IEnumerable<BookingRequestDto>>(bookings);
    }
}

// --- Get My Booking Requests ---
public record GetMyBookingRequestsQuery(Guid UserId) : IRequest<IEnumerable<BookingRequestDto>>;

public class GetMyBookingRequestsQueryHandler : IRequestHandler<GetMyBookingRequestsQuery, IEnumerable<BookingRequestDto>>
{
    private readonly IBookingRequestRepository _bookingRepo;
    private readonly IMapper _mapper;

    public GetMyBookingRequestsQueryHandler(IBookingRequestRepository bookingRepo, IMapper mapper)
    {
        _bookingRepo = bookingRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BookingRequestDto>> Handle(GetMyBookingRequestsQuery request, CancellationToken cancellationToken)
    {
        var bookings = await _bookingRepo.GetByUserIdAsync(request.UserId);
        return _mapper.Map<IEnumerable<BookingRequestDto>>(bookings);
    }
}

