using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tapoi.Application.Common;
using Tapoi.Application.DTOs;
using Tapoi.Application.Trips.Commands;
using Tapoi.Application.Trips.Queries;

namespace Tapoi.Api.Controllers;

public class TripsController : ApiControllerBase
{
    private readonly ICurrentUserService _currentUser;

    public TripsController(ICurrentUserService currentUser) => _currentUser = currentUser;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search(
        [FromQuery] string? query, [FromQuery] string? arrivalCity,
        [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice,
        [FromQuery] DateOnly? startDate, [FromQuery] DateOnly? endDate,
        [FromQuery] string? sortBy, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await Mediator.Send(new SearchTripsQuery(
            query, arrivalCity, minPrice, maxPrice, startDate, endDate, sortBy, page, pageSize));
        return Ok(result);
    }

    [HttpGet("featured")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeatured()
    {
        var result = await Mediator.Send(new GetFeaturedTripQuery());
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{tripId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid tripId)
    {
        var result = await Mediator.Send(new GetTripByIdQuery(tripId));
        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateTripRequest request)
    {
        var tripId = await Mediator.Send(new CreateTripCommand(
            _currentUser.UserId, request.Title, request.Description,
            request.DepartureCity, request.ArrivalCity, request.ArrivalCountry,
            request.StartDate, request.EndDate, request.Price, request.TotalSpots,
            request.ImageUrl, request.Latitude, request.Longitude,
            request.ProgramItems));
        return CreatedAtAction(nameof(GetById), new { tripId }, new { id = tripId });
    }

    [HttpPut("{tripId:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid tripId, [FromBody] UpdateTripRequest request)
    {
        await Mediator.Send(new UpdateTripCommand(
            tripId, _currentUser.UserId, request.Title, request.Description,
            request.Price, request.AvailableSpots, request.ImageUrl, request.ProgramItems));
        return NoContent();
    }

    [HttpDelete("{tripId:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid tripId)
    {
        await Mediator.Send(new DeleteTripCommand(tripId, _currentUser.UserId));
        return NoContent();
    }

    [HttpGet("{tripId:guid}/reviews")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTripReviews(Guid tripId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await Mediator.Send(new GetTripReviewsQuery(tripId, page, pageSize));
        return Ok(result);
    }
}

public record CreateTripRequest(
    string Title, string? Description, string DepartureCity, string ArrivalCity,
    string? ArrivalCountry, DateOnly StartDate, DateOnly EndDate, decimal Price,
    int TotalSpots, string? ImageUrl, double? Latitude, double? Longitude,
    List<ProgramItemDto> ProgramItems);

public record UpdateTripRequest(
    string? Title, string? Description, decimal? Price, int? AvailableSpots,
    string? ImageUrl, List<ProgramItemDto>? ProgramItems);

