using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tapoi.Application.Common;
using Tapoi.Application.Reviews.Commands;

namespace Tapoi.Api.Controllers;

[Authorize]
public class ReviewsController : ApiControllerBase
{
    private readonly ICurrentUserService _currentUser;

    public ReviewsController(ICurrentUserService currentUser) => _currentUser = currentUser;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewRequest request)
    {
        var id = await Mediator.Send(new CreateReviewCommand(
            _currentUser.UserId, request.TargetUserId, request.TripId,
            request.Rating, request.Comment));
        return Ok(new { id });
    }
}

public record CreateReviewRequest(Guid TargetUserId, Guid? TripId, int Rating, string? Comment);

