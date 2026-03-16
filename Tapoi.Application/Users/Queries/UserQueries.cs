using AutoMapper;
using MediatR;
using Tapoi.Application.Common;
using Tapoi.Application.Common.Exceptions;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.Users.Queries;

// --- Get User Profile ---
public record GetUserProfileQuery(Guid UserId) : IRequest<UserProfileDto>;

public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, UserProfileDto>
{
    private readonly IUserRepository _userRepo;
    private readonly IReviewRepository _reviewRepo;
    private readonly IMapper _mapper;

    public GetUserProfileQueryHandler(IUserRepository userRepo, IReviewRepository reviewRepo, IMapper mapper)
    {
        _userRepo = userRepo;
        _reviewRepo = reviewRepo;
        _mapper = mapper;
    }

    public async Task<UserProfileDto> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepo.GetByIdAsync(request.UserId)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        var dto = _mapper.Map<UserProfileDto>(user);
        dto.AverageRating = await _reviewRepo.GetAverageRatingAsync(user.Id);
        dto.ReviewCount = await _reviewRepo.GetReviewCountAsync(user.Id);
        return dto;
    }
}

// --- Get Current User ---
public record GetCurrentUserQuery : IRequest<UserProfileDto>;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserProfileDto>
{
    private readonly ICurrentUserService _currentUser;
    private readonly IUserRepository _userRepo;
    private readonly IReviewRepository _reviewRepo;
    private readonly IMapper _mapper;

    public GetCurrentUserQueryHandler(ICurrentUserService currentUser, IUserRepository userRepo,
        IReviewRepository reviewRepo, IMapper mapper)
    {
        _currentUser = currentUser;
        _userRepo = userRepo;
        _reviewRepo = reviewRepo;
        _mapper = mapper;
    }

    public async Task<UserProfileDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepo.GetByIdAsync(_currentUser.UserId)
            ?? throw new NotFoundException(nameof(User), _currentUser.UserId);

        var dto = _mapper.Map<UserProfileDto>(user);
        dto.AverageRating = await _reviewRepo.GetAverageRatingAsync(user.Id);
        dto.ReviewCount = await _reviewRepo.GetReviewCountAsync(user.Id);
        return dto;
    }
}

// --- Get User Reviews ---
public record GetUserReviewsQuery(Guid TargetUserId, int Page = 1, int PageSize = 10) : IRequest<PagedResult<ReviewDto>>;

public class GetUserReviewsQueryHandler : IRequestHandler<GetUserReviewsQuery, PagedResult<ReviewDto>>
{
    private readonly IReviewRepository _reviewRepo;
    private readonly IMapper _mapper;

    public GetUserReviewsQueryHandler(IReviewRepository reviewRepo, IMapper mapper)
    {
        _reviewRepo = reviewRepo;
        _mapper = mapper;
    }

    public async Task<PagedResult<ReviewDto>> Handle(GetUserReviewsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _reviewRepo.GetPagedByTargetUserAsync(request.TargetUserId, request.Page, request.PageSize);

        return new PagedResult<ReviewDto>
        {
            Items = _mapper.Map<IEnumerable<ReviewDto>>(items),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}

// --- Get User Stats ---
public record GetUserStatsQuery(Guid UserId) : IRequest<UserStatsDto>;

public class GetUserStatsQueryHandler : IRequestHandler<GetUserStatsQuery, UserStatsDto>
{
    private readonly IReviewRepository _reviewRepo;

    public GetUserStatsQueryHandler(IReviewRepository reviewRepo) => _reviewRepo = reviewRepo;

    public async Task<UserStatsDto> Handle(GetUserStatsQuery request, CancellationToken cancellationToken)
    {
        return new UserStatsDto
        {
            UserId = request.UserId,
            AverageRating = await _reviewRepo.GetAverageRatingAsync(request.UserId),
            ReviewCount = await _reviewRepo.GetReviewCountAsync(request.UserId)
        };
    }
}

