using AutoMapper;
using MediatR;
using Tapoi.Application.Common;
using Tapoi.Application.Common.Exceptions;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.Trips.Queries;

// --- Search Trips ---
public record SearchTripsQuery(
    string? Query, string? ArrivalCity, decimal? MinPrice, decimal? MaxPrice,
    DateOnly? StartDate, DateOnly? EndDate, string? SortBy,
    int Page = 1, int PageSize = 10) : IRequest<PagedResult<TripSummaryDto>>;

public class SearchTripsQueryHandler : IRequestHandler<SearchTripsQuery, PagedResult<TripSummaryDto>>
{
    private readonly ITripRepository _tripRepo;
    private readonly IFavoriteRepository _favRepo;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;

    public SearchTripsQueryHandler(ITripRepository tripRepo, IFavoriteRepository favRepo,
        ICurrentUserService currentUser, IMapper mapper)
    {
        _tripRepo = tripRepo;
        _favRepo = favRepo;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<PagedResult<TripSummaryDto>> Handle(SearchTripsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _tripRepo.SearchAsync(
            request.Query, request.ArrivalCity, request.MinPrice, request.MaxPrice,
            request.StartDate, request.EndDate, request.SortBy, request.Page, request.PageSize);

        var dtos = _mapper.Map<IEnumerable<TripSummaryDto>>(items).ToList();

        if (_currentUser.IsAuthenticated)
        {
            foreach (var dto in dtos)
                dto.IsFavorite = await _favRepo.ExistsAsync(_currentUser.UserId, dto.Id);
        }

        return new PagedResult<TripSummaryDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}

// --- Get Trip By Id ---
public record GetTripByIdQuery(Guid TripId) : IRequest<TripDetailDto>;

public class GetTripByIdQueryHandler : IRequestHandler<GetTripByIdQuery, TripDetailDto>
{
    private readonly ITripRepository _tripRepo;
    private readonly IReviewRepository _reviewRepo;
    private readonly IFavoriteRepository _favRepo;
    private readonly ICurrentUserService _currentUser;
    private readonly IMapper _mapper;

    public GetTripByIdQueryHandler(ITripRepository tripRepo, IReviewRepository reviewRepo,
        IFavoriteRepository favRepo, ICurrentUserService currentUser, IMapper mapper)
    {
        _tripRepo = tripRepo;
        _reviewRepo = reviewRepo;
        _favRepo = favRepo;
        _currentUser = currentUser;
        _mapper = mapper;
    }

    public async Task<TripDetailDto> Handle(GetTripByIdQuery request, CancellationToken cancellationToken)
    {
        var trip = await _tripRepo.GetByIdWithDetailsAsync(request.TripId)
            ?? throw new NotFoundException(nameof(Trip), request.TripId);

        var dto = _mapper.Map<TripDetailDto>(trip);

        var organizerDto = _mapper.Map<UserProfileDto>(trip.Organizer);
        organizerDto.AverageRating = await _reviewRepo.GetAverageRatingAsync(trip.OrganizerId);
        organizerDto.ReviewCount = await _reviewRepo.GetReviewCountAsync(trip.OrganizerId);
        dto.Organizer = organizerDto;

        var (reviews, _) = await _reviewRepo.GetPagedByTripAsync(request.TripId, 1, 5);
        dto.Reviews = _mapper.Map<List<ReviewDto>>(reviews);

        if (_currentUser.IsAuthenticated)
            dto.IsFavorite = await _favRepo.ExistsAsync(_currentUser.UserId, trip.Id);

        return dto;
    }
}

// --- Get Featured Trip ---
public record GetFeaturedTripQuery : IRequest<TripSummaryDto?>;

public class GetFeaturedTripQueryHandler : IRequestHandler<GetFeaturedTripQuery, TripSummaryDto?>
{
    private readonly ITripRepository _tripRepo;
    private readonly IMapper _mapper;

    public GetFeaturedTripQueryHandler(ITripRepository tripRepo, IMapper mapper)
    {
        _tripRepo = tripRepo;
        _mapper = mapper;
    }

    public async Task<TripSummaryDto?> Handle(GetFeaturedTripQuery request, CancellationToken cancellationToken)
    {
        var trip = await _tripRepo.GetFeaturedAsync();
        return trip is null ? null : _mapper.Map<TripSummaryDto>(trip);
    }
}

// --- Get Trips By Organizer ---
public record GetTripsByOrganizerQuery(Guid OrganizerId) : IRequest<IEnumerable<TripSummaryDto>>;

public class GetTripsByOrganizerQueryHandler : IRequestHandler<GetTripsByOrganizerQuery, IEnumerable<TripSummaryDto>>
{
    private readonly ITripRepository _tripRepo;
    private readonly IMapper _mapper;

    public GetTripsByOrganizerQueryHandler(ITripRepository tripRepo, IMapper mapper)
    {
        _tripRepo = tripRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TripSummaryDto>> Handle(GetTripsByOrganizerQuery request, CancellationToken cancellationToken)
    {
        var trips = await _tripRepo.GetByOrganizerIdAsync(request.OrganizerId);
        return _mapper.Map<IEnumerable<TripSummaryDto>>(trips);
    }
}

// --- Get Trip Reviews ---
public record GetTripReviewsQuery(Guid TripId, int Page = 1, int PageSize = 10) : IRequest<PagedResult<ReviewDto>>;

public class GetTripReviewsQueryHandler : IRequestHandler<GetTripReviewsQuery, PagedResult<ReviewDto>>
{
    private readonly IReviewRepository _reviewRepo;
    private readonly IMapper _mapper;

    public GetTripReviewsQueryHandler(IReviewRepository reviewRepo, IMapper mapper)
    {
        _reviewRepo = reviewRepo;
        _mapper = mapper;
    }

    public async Task<PagedResult<ReviewDto>> Handle(GetTripReviewsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _reviewRepo.GetPagedByTripAsync(request.TripId, request.Page, request.PageSize);

        return new PagedResult<ReviewDto>
        {
            Items = _mapper.Map<IEnumerable<ReviewDto>>(items),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}

