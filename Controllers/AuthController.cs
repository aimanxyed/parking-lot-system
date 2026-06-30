// AuthController.cs
using Microsoft.AspNetCore.Mvc;
using parking_lot_system.Interfaces;
using parking_lot_system.Services;
using ParkingLotAPI.Application.DTOs.Requests;

namespace parking_lot_system.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var result = _authService.Login(request);

        if (result == null)
            return Unauthorized(new { message = "Invalid username or password." });

        return Ok(result);
    }
}