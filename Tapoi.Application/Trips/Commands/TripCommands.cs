using FluentValidation;
using MediatR;
using Tapoi.Application.Common.Exceptions;
using Tapoi.Application.DTOs;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.Trips.Commands;

// --- Create Trip ---
public record CreateTripCommand(
    Guid OrganizerId, string Title, string? Description,
    string DepartureCity, string ArrivalCity, string? ArrivalCountry,
    DateOnly StartDate, DateOnly EndDate, decimal Price, int TotalSpots,
    string? ImageUrl, double? Latitude, double? Longitude,
    List<ProgramItemDto> ProgramItems) : IRequest<Guid>;

public class CreateTripCommandValidator : AbstractValidator<CreateTripCommand>
{
    public CreateTripCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DepartureCity).NotEmpty();
        RuleFor(x => x.ArrivalCity).NotEmpty();
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).NotEmpty().GreaterThanOrEqualTo(x => x.StartDate);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TotalSpots).GreaterThan(0);
    }
}

public class CreateTripCommandHandler : IRequestHandler<CreateTripCommand, Guid>
{
    private readonly ITripRepository _tripRepo;

    public CreateTripCommandHandler(ITripRepository tripRepo) => _tripRepo = tripRepo;

    public async Task<Guid> Handle(CreateTripCommand request, CancellationToken cancellationToken)
    {
        var trip = new Trip
        {
            Id = Guid.NewGuid(),
            OrganizerId = request.OrganizerId,
            Title = request.Title,
            Description = request.Description,
            DepartureCity = request.DepartureCity,
            ArrivalCity = request.ArrivalCity,
            ArrivalCountry = request.ArrivalCountry,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Price = request.Price,
            TotalSpots = request.TotalSpots,
            AvailableSpots = request.TotalSpots,
            ImageUrl = request.ImageUrl,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            ProgramItems = request.ProgramItems.Select(p => new ProgramItem
            {
                Id = Guid.NewGuid(),
                Icon = p.Icon,
                Label = p.Label
            }).ToList()
        };

        await _tripRepo.AddAsync(trip);
        return trip.Id;
    }
}

// --- Update Trip ---
public record UpdateTripCommand(
    Guid TripId, Guid OrganizerId, string? Title, string? Description,
    decimal? Price, int? AvailableSpots, string? ImageUrl,
    List<ProgramItemDto>? ProgramItems) : IRequest<Unit>;

public class UpdateTripCommandHandler : IRequestHandler<UpdateTripCommand, Unit>
{
    private readonly ITripRepository _tripRepo;

    public UpdateTripCommandHandler(ITripRepository tripRepo) => _tripRepo = tripRepo;

    public async Task<Unit> Handle(UpdateTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await _tripRepo.GetByIdWithDetailsAsync(request.TripId)
            ?? throw new NotFoundException(nameof(Trip), request.TripId);

        if (trip.OrganizerId != request.OrganizerId)
            throw new ForbiddenException();

        if (request.Title is not null) trip.Title = request.Title;
        if (request.Description is not null) trip.Description = request.Description;
        if (request.Price.HasValue) trip.Price = request.Price.Value;
        if (request.AvailableSpots.HasValue) trip.AvailableSpots = request.AvailableSpots.Value;
        if (request.ImageUrl is not null) trip.ImageUrl = request.ImageUrl;

        if (request.ProgramItems is not null)
        {
            trip.ProgramItems.Clear();
            foreach (var p in request.ProgramItems)
            {
                trip.ProgramItems.Add(new ProgramItem
                {
                    Id = Guid.NewGuid(),
                    TripId = trip.Id,
                    Icon = p.Icon,
                    Label = p.Label
                });
            }
        }

        trip.UpdatedAt = DateTime.UtcNow;
        await _tripRepo.UpdateAsync(trip);
        return Unit.Value;
    }
}

// --- Delete (Soft) Trip ---
public record DeleteTripCommand(Guid TripId, Guid OrganizerId) : IRequest<Unit>;

public class DeleteTripCommandHandler : IRequestHandler<DeleteTripCommand, Unit>
{
    private readonly ITripRepository _tripRepo;

    public DeleteTripCommandHandler(ITripRepository tripRepo) => _tripRepo = tripRepo;

    public async Task<Unit> Handle(DeleteTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await _tripRepo.GetByIdAsync(request.TripId)
            ?? throw new NotFoundException(nameof(Trip), request.TripId);

        if (trip.OrganizerId != request.OrganizerId)
            throw new ForbiddenException();

        trip.IsActive = false;
        trip.UpdatedAt = DateTime.UtcNow;
        await _tripRepo.UpdateAsync(trip);
        return Unit.Value;
    }
}

