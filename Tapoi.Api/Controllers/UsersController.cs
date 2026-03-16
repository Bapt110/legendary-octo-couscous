using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tapoi.Application.Common;
using Tapoi.Application.Users.Commands;
using Tapoi.Application.Users.Queries;

namespace Tapoi.Api.Controllers;

[Authorize]
public class UsersController : ApiControllerBase
{
    private readonly ICurrentUserService _currentUser;

    public UsersController(ICurrentUserService currentUser) => _currentUser = currentUser;

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var result = await Mediator.Send(new GetCurrentUserQuery());
        return Ok(result);
    }

    [HttpGet("{userId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetUserProfile(Guid userId)
    {
        var result = await Mediator.Send(new GetUserProfileQuery(userId));
        return Ok(result);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        await Mediator.Send(new UpdateUserProfileCommand(
            _currentUser.UserId, request.FullName, request.Bio,
            request.Age, request.StudyField, request.ProfilePictureUrl));
        return NoContent();
    }

    [HttpPost("me/interests")]
    public async Task<IActionResult> AddInterest([FromBody] AddInterestRequest request)
    {
        var result = await Mediator.Send(new AddUserInterestCommand(
            _currentUser.UserId, request.Label, request.Icon));
        return Ok(result);
    }

    [HttpDelete("me/interests/{interestId:guid}")]
    public async Task<IActionResult> RemoveInterest(Guid interestId)
    {
        await Mediator.Send(new RemoveUserInterestCommand(_currentUser.UserId, interestId));
        return NoContent();
    }

    [HttpGet("{userId:guid}/reviews")]
    [AllowAnonymous]
    public async Task<IActionResult> GetUserReviews(Guid userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await Mediator.Send(new GetUserReviewsQuery(userId, page, pageSize));
        return Ok(result);
    }

    [HttpGet("{userId:guid}/stats")]
    [AllowAnonymous]
    public async Task<IActionResult> GetUserStats(Guid userId)
    {
        var result = await Mediator.Send(new GetUserStatsQuery(userId));
        return Ok(result);
    }
}

public record UpdateProfileRequest(string? FullName, string? Bio, int? Age, string? StudyField, string? ProfilePictureUrl);
public record AddInterestRequest(string Label, string Icon);

