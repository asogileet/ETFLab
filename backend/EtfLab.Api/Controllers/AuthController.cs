using EtfLab.Api.Models;
using EtfLab.Identity.Services;
using Microsoft.AspNetCore.Mvc;

namespace EtfLab.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly JwtService _jwtService;

    public AuthController(JwtService jwtService)
    {
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        if (req.Username == "admin" && req.Password == "1234")
        {
            var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var token = _jwtService.GenerateToken(userId, req.Username);
            return Ok(new { token, userId });
        }

        return Unauthorized();
    }
}
