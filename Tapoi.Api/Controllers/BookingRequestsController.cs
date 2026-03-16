using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tapoi.Application.BookingRequests.Commands;
using Tapoi.Application.BookingRequests.Queries;
using Tapoi.Application.Common;

namespace Tapoi.Api.Controllers;

[Authorize]
public class BookingRequestsController : ApiControllerBase
{
    private readonly ICurrentUserService _currentUser;

    public BookingRequestsController(ICurrentUserService currentUser) => _currentUser = currentUser;

    [HttpPost("~/api/trips/{tripId:guid}/booking-requests")]
    public async Task<IActionResult> Send(Guid tripId, [FromBody] SendBookingRequest request)
    {
        var id = await Mediator.Send(new SendBookingRequestCommand(tripId, _currentUser.UserId, request.Message));
        return CreatedAtAction(null, new { id });
    }

    [HttpGet("~/api/trips/{tripId:guid}/booking-requests")]
    public async Task<IActionResult> GetByTrip(Guid tripId)
    {
        var result = await Mediator.Send(new GetBookingRequestsByTripQuery(tripId, _currentUser.UserId));
        return Ok(result);
    }

    [HttpPut("{requestId:guid}/accept")]
    public async Task<IActionResult> Accept(Guid requestId)
    {
        await Mediator.Send(new AcceptBookingRequestCommand(requestId, _currentUser.UserId));
        return NoContent();
    }

    [HttpPut("{requestId:guid}/reject")]
    public async Task<IActionResult> Reject(Guid requestId)
    {
        await Mediator.Send(new RejectBookingRequestCommand(requestId, _currentUser.UserId));
        return NoContent();
    }

    [HttpDelete("{requestId:guid}")]
    public async Task<IActionResult> Cancel(Guid requestId)
    {
        await Mediator.Send(new CancelBookingRequestCommand(requestId, _currentUser.UserId));
        return NoContent();
    }

    [HttpGet("~/api/users/me/booking-requests")]
    public async Task<IActionResult> GetMyRequests()
    {
        var result = await Mediator.Send(new GetMyBookingRequestsQuery(_currentUser.UserId));
        return Ok(result);
    }
}

public record SendBookingRequest(string? Message);

