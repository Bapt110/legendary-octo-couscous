using AutoMapper;
using MediatR;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.Recommendations.Queries;

public record GetRecommendationsQuery(Guid UserId, int Limit = 10) : IRequest<IEnumerable<RecommendationDto>>;

public class GetRecommendationsQueryHandler : IRequestHandler<GetRecommendationsQuery, IEnumerable<RecommendationDto>>
{
    private readonly IRecommendationRepository _recoRepo;
    private readonly IMapper _mapper;

    public GetRecommendationsQueryHandler(IRecommendationRepository recoRepo, IMapper mapper)
    {
        _recoRepo = recoRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<RecommendationDto>> Handle(GetRecommendationsQuery request, CancellationToken cancellationToken)
    {
        var recommendations = await _recoRepo.GetByUserIdAsync(request.UserId, request.Limit);

        return recommendations.Select(r => new RecommendationDto
        {
            Id = r.Id,
            IsForYou = r.IsForYou,
            Trip = _mapper.Map<TripSummaryDto>(r.Trip)
        });
    }
}

