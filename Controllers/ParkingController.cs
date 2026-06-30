using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using parking_lot_system.Services;
using ParkingLotAPI.Application.DTOs.Requests;



namespace parking_lot_system.Controllers;

[ApiController]
[Route("api/parking")]
public class ParkingController : ControllerBase
{
    private readonly IParkingService _parkingService;

    public ParkingController(IParkingService parkingService)
    {
        _parkingService = parkingService;
    }

    [HttpPost("park")]
    [Authorize]
    public async Task<IActionResult> Park([FromBody] ParkVehicleRequest request)
    {
        var ticket = await _parkingService.ParkVehicleAsync(request);
        return CreatedAtAction(nameof(GetTicket), new { ticketId = ticket.TicketId }, ticket);
    }

    [HttpPut("exit/{ticketId}")]
   
    public async Task<IActionResult> Exit(int ticketId)
    {
        var result = await _parkingService.ExitVehicleAsync(ticketId);
        return Ok(result);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var tickets = await _parkingService.GetActiveTicketsAsync();
        return Ok(tickets);
    }

    [HttpGet("ticket/{ticketId}")]
    public async Task<IActionResult> GetTicket(int ticketId)
    {
        var ticket = await _parkingService.GetTicketByIdAsync(ticketId);
        return Ok(ticket);
    }
}
