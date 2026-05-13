using Lab3.Auth.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab3.Auth.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest req)
    {
        var result = _auth.Register(req.Username, req.Password);
        return result.Success ? StatusCode(StatusCodes.Status201Created, new { result.Message }) : BadRequest(new { result.Message });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        var result = _auth.Login(req.Username, req.Password);
        return result.Success ? Ok(new { result.Message }) : Unauthorized(new { result.Message });
    }

    [HttpPost("change-password")]
    public IActionResult ChangePassword([FromBody] ChangePasswordRequest req)
    {
        var result = _auth.ChangePassword(req.Username, req.OldPassword, req.NewPassword);
        return result.Success ? Ok(new { result.Message }) : BadRequest(new { result.Message });
    }

    [HttpGet("users")]
    public IActionResult GetUsers() => Ok(new { users = _auth.GetUsers() });
}

public record RegisterRequest(string Username, string Password);
public record LoginRequest(string Username, string Password);
public record ChangePasswordRequest(string Username, string OldPassword, string NewPassword);
