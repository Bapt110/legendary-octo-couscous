using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tapoi.Application.Common;
using Tapoi.Application.Favorites.Commands;
using Tapoi.Application.Favorites.Queries;

namespace Tapoi.Api.Controllers;

[Authorize]
public class FavoritesController : ApiControllerBase
{
    private readonly ICurrentUserService _currentUser;

    public FavoritesController(ICurrentUserService currentUser) => _currentUser = currentUser;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await Mediator.Send(new GetFavoritesQuery(_currentUser.UserId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddFavoriteRequest request)
    {
        await Mediator.Send(new AddFavoriteCommand(_currentUser.UserId, request.TripId));
        return NoContent();
    }

    [HttpDelete("{tripId:guid}")]
    public async Task<IActionResult> Remove(Guid tripId)
    {
        await Mediator.Send(new RemoveFavoriteCommand(_currentUser.UserId, tripId));
        return NoContent();
    }
}

public record AddFavoriteRequest(Guid TripId);

