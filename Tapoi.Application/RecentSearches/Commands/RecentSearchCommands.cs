using AutoMapper;
using MediatR;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.RecentSearches.Commands;

// --- Save Recent Search ---
public record SaveRecentSearchCommand(
    Guid UserId, string Query, string? Destination,
    string? SubLabel, string? IconType) : IRequest<RecentSearchDto>;

public class SaveRecentSearchCommandHandler : IRequestHandler<SaveRecentSearchCommand, RecentSearchDto>
{
    private readonly IRecentSearchRepository _repo;
    private readonly IMapper _mapper;

    public SaveRecentSearchCommandHandler(IRecentSearchRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<RecentSearchDto> Handle(SaveRecentSearchCommand request, CancellationToken cancellationToken)
    {
        var search = new RecentSearch
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Query = request.Query,
            Destination = request.Destination,
            SubLabel = request.SubLabel,
            IconType = request.IconType,
            SearchedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(search);
        return _mapper.Map<RecentSearchDto>(search);
    }
}

// --- Clear Recent Searches ---
public record ClearRecentSearchesCommand(Guid UserId) : IRequest<Unit>;

public class ClearRecentSearchesCommandHandler : IRequestHandler<ClearRecentSearchesCommand, Unit>
{
    private readonly IRecentSearchRepository _repo;

    public ClearRecentSearchesCommandHandler(IRecentSearchRepository repo) => _repo = repo;

    public async Task<Unit> Handle(ClearRecentSearchesCommand request, CancellationToken cancellationToken)
    {
        await _repo.ClearByUserIdAsync(request.UserId);
        return Unit.Value;
    }
}

