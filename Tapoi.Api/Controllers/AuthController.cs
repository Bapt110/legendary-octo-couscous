using Microsoft.AspNetCore.Mvc;
using Tapoi.Application.Users.Commands;

namespace Tapoi.Api.Controllers;

public class AuthController : ApiControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await Mediator.Send(new RegisterUserCommand(
            request.Username, request.Email, request.Password,
            request.FullName, request.Age, request.StudyField));
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await Mediator.Send(new LoginUserCommand(request.Email, request.Password));
        return Ok(result);
    }
}

public record RegisterRequest(
    string Username, string Email, string Password,
    string FullName, int? Age, string? StudyField);

public record LoginRequest(string Email, string Password);

