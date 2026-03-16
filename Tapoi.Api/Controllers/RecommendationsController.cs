using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tapoi.Application.Common;
using Tapoi.Application.Recommendations.Queries;

namespace Tapoi.Api.Controllers;

[Authorize]
public class RecommendationsController : ApiControllerBase
{
    private readonly ICurrentUserService _currentUser;

    public RecommendationsController(ICurrentUserService currentUser) => _currentUser = currentUser;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int limit = 10)
    {
        var result = await Mediator.Send(new GetRecommendationsQuery(_currentUser.UserId, limit));
        return Ok(result);
    }
}

