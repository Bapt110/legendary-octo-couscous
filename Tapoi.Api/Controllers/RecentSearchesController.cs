using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tapoi.Application.Common;
using Tapoi.Application.RecentSearches.Commands;
using Tapoi.Application.RecentSearches.Queries;

namespace Tapoi.Api.Controllers;

[Authorize]
[Route("api/recent-searches")]
public class RecentSearchesController : ApiControllerBase
{
    private readonly ICurrentUserService _currentUser;

    public RecentSearchesController(ICurrentUserService currentUser) => _currentUser = currentUser;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await Mediator.Send(new GetRecentSearchesQuery(_currentUser.UserId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Save([FromBody] SaveSearchRequest request)
    {
        var result = await Mediator.Send(new SaveRecentSearchCommand(
            _currentUser.UserId, request.Query, request.Destination, request.SubLabel, request.IconType));
        return Ok(result);
    }

    [HttpDelete]
    public async Task<IActionResult> Clear()
    {
        await Mediator.Send(new ClearRecentSearchesCommand(_currentUser.UserId));
        return NoContent();
    }
}

public record SaveSearchRequest(string Query, string? Destination, string? SubLabel, string? IconType);

