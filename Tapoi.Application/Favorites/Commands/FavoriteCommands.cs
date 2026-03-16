using MediatR;
using Tapoi.Application.Common.Exceptions;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.Favorites.Commands;

// --- Add Favorite ---
public record AddFavoriteCommand(Guid UserId, Guid TripId) : IRequest<Unit>;

public class AddFavoriteCommandHandler : IRequestHandler<AddFavoriteCommand, Unit>
{
    private readonly IFavoriteRepository _favRepo;
    private readonly ITripRepository _tripRepo;

    public AddFavoriteCommandHandler(IFavoriteRepository favRepo, ITripRepository tripRepo)
    {
        _favRepo = favRepo;
        _tripRepo = tripRepo;
    }

    public async Task<Unit> Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        _ = await _tripRepo.GetByIdAsync(request.TripId)
            ?? throw new NotFoundException(nameof(Trip), request.TripId);

        if (await _favRepo.ExistsAsync(request.UserId, request.TripId))
            throw new ConflictException("This trip is already in your favorites.");

        await _favRepo.AddAsync(new Favorite
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            TripId = request.TripId,
            CreatedAt = DateTime.UtcNow
        });

        return Unit.Value;
    }
}

// --- Remove Favorite ---
public record RemoveFavoriteCommand(Guid UserId, Guid TripId) : IRequest<Unit>;

public class RemoveFavoriteCommandHandler : IRequestHandler<RemoveFavoriteCommand, Unit>
{
    private readonly IFavoriteRepository _favRepo;

    public RemoveFavoriteCommandHandler(IFavoriteRepository favRepo) => _favRepo = favRepo;

    public async Task<Unit> Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        await _favRepo.DeleteAsync(request.UserId, request.TripId);
        return Unit.Value;
    }
}

