using AutoMapper;
using MediatR;
using Tapoi.Application.Common;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.Favorites.Queries;

public record GetFavoritesQuery(Guid UserId) : IRequest<IEnumerable<TripSummaryDto>>;

public class GetFavoritesQueryHandler : IRequestHandler<GetFavoritesQuery, IEnumerable<TripSummaryDto>>
{
    private readonly IFavoriteRepository _favRepo;
    private readonly IMapper _mapper;

    public GetFavoritesQueryHandler(IFavoriteRepository favRepo, IMapper mapper)
    {
        _favRepo = favRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TripSummaryDto>> Handle(GetFavoritesQuery request, CancellationToken cancellationToken)
    {
        var favorites = await _favRepo.GetByUserIdAsync(request.UserId);
        var dtos = favorites.Select(f =>
        {
            var dto = _mapper.Map<TripSummaryDto>(f.Trip);
            dto.IsFavorite = true;
            return dto;
        });
        return dtos;
    }
}

