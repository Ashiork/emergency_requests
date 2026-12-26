using Microsoft.AspNetCore.Mvc;
using EmergencyRequests.Dtos;
using EmergencyRequests.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace EmergencyRequests.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ITicketService ticketService, ILogger<TicketsController> logger)
    {
        _ticketService = ticketService;
        _logger = logger;
    }

    // Создать заявку
    [HttpPost]
    [Authorize(Roles = "Dispatcher")]
    public ActionResult<TicketResponse> Create([FromBody] CreateTicketRequest request)
    {
        try
        {
            var ticket = _ticketService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CreateTicket failed; siteId={SiteId}", request.SiteId);
            return Problem(statusCode: 500, title: "Не удалось обработать запрос");
        }
    }

    // Список заявок
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TicketResponse>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<TicketResponse>> GetAll()
    {
        return Ok(_ticketService.GetAll());
    }

    // 1 заявка
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TicketResponse> GetById(int id)
    {
        var ticket = _ticketService.GetById(id);
        if (ticket is null)
            return NotFound();

        return Ok(ticket);
    }

    // Назначить исполнителя
    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "Dispatcher")]
    public ActionResult<TicketResponse> Assign(int id, [FromBody] AssignTicketRequest request)
    {
        try
        {
            var ticket = _ticketService.Assign(id, request.AssigneeUserId);
            if (ticket is null)
                return NotFound();

            return Ok(ticket);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { title = ex.Message });
        }
    }

    // Сменить статус
    [HttpPatch("{id:int}/status")]
    public ActionResult<TicketResponse> ChangeStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        var ticket = _ticketService.GetById(id);
        if (ticket is null) return NotFound();

        if (role == "Brigadier" && ticket.AssigneeUserId != userId)
        {
            return Forbid();
        }

        if (role == "Dispatcher")
        {
            return Forbid();
        }

        try
        {
            var updated = _ticketService.ChangeStatus(id, request.Status);
            return Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { title = ex.Message });
        }
    }
}