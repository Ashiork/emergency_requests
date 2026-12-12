using Microsoft.AspNetCore.Mvc;
using EmergencyRequests.Dtos;
using EmergencyRequests.Services;

namespace EmergencyRequests.Controllers;

[ApiController]
[Route("api/[controller]")]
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
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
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
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TicketResponse> Assign(int id, [FromBody] AssignTicketRequest request)
    {
        var ticket = _ticketService.Assign(id, request.AssigneeUserId);
        if (ticket is null)
            return NotFound();

        return Ok(ticket);
    }

    // Сменить статус
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<TicketResponse> ChangeStatus(int id, [FromBody] ChangeStatusRequest request)
    {
        try
        {
            var ticket = _ticketService.ChangeStatus(id, request.Status);
            if (ticket is null)
                return NotFound();

            return Ok(ticket);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { title = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { title = ex.Message });
        }
    }
}