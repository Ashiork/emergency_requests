using Microsoft.AspNetCore.Mvc;
using EmergencyRequests.Services;

namespace EmergencyRequests.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new { message = "TicketsController is ready (ЛР7)" });
    }
}