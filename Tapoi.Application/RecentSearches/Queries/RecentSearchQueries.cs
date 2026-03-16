using AutoMapper;
using MediatR;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.RecentSearches.Queries;

public record GetRecentSearchesQuery(Guid UserId) : IRequest<IEnumerable<RecentSearchDto>>;

public class GetRecentSearchesQueryHandler : IRequestHandler<GetRecentSearchesQuery, IEnumerable<RecentSearchDto>>
{
    private readonly IRecentSearchRepository _repo;
    private readonly IMapper _mapper;

    public GetRecentSearchesQueryHandler(IRecentSearchRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<RecentSearchDto>> Handle(GetRecentSearchesQuery request, CancellationToken cancellationToken)
    {
        var searches = await _repo.GetByUserIdAsync(request.UserId);
        return _mapper.Map<IEnumerable<RecentSearchDto>>(searches);
    }
}

