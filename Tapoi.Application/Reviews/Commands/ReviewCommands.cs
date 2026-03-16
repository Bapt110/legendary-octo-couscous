using FluentValidation;
using MediatR;
using Tapoi.Application.Common.Exceptions;
using Tapoi.Domain.Entities;
using Tapoi.Domain.Interfaces;

namespace Tapoi.Application.Reviews.Commands;

public record CreateReviewCommand(
    Guid ReviewerId, Guid TargetUserId, Guid? TripId,
    int Rating, string? Comment) : IRequest<Guid>;

public class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewCommandValidator()
    {
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.TargetUserId).NotEmpty();
        RuleFor(x => x.ReviewerId).NotEmpty();
    }
}

public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand, Guid>
{
    private readonly IReviewRepository _reviewRepo;
    private readonly IBookingRequestRepository _bookingRepo;

    public CreateReviewCommandHandler(IReviewRepository reviewRepo, IBookingRequestRepository bookingRepo)
    {
        _reviewRepo = reviewRepo;
        _bookingRepo = bookingRepo;
    }

    public async Task<Guid> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        if (request.TripId.HasValue)
        {
            var hasAccepted = await _bookingRepo.HasAcceptedBookingAsync(request.TripId.Value, request.ReviewerId);
            if (!hasAccepted)
                throw new ForbiddenException("You can only review a trip you have been accepted to.");
        }

        var review = new Review
        {
            Id = Guid.NewGuid(),
            TripId = request.TripId,
            ReviewerId = request.ReviewerId,
            TargetUserId = request.TargetUserId,
            Rating = request.Rating,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepo.AddAsync(review);
        return review.Id;
    }
}

