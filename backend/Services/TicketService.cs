using EmergencyRequests.Dtos;
using EmergencyRequests.Models;

namespace EmergencyRequests.Services;

public class TicketService : ITicketService
{
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;

    public TicketResponse Create(CreateTicketRequest request)
    {
        var ticket = new Ticket
        {
            Id = _nextId++,
            Number = $"AVR-2026-{_nextId - 1:D4}",
            Title = request.Title.Trim(),
            SiteId = request.SiteId,
            Description = request.Description.Trim(),
            Status = "New",
            AssigneeUserId = null
        };

        _tickets.Add(ticket);
        return ToResponse(ticket);
    }

    public IReadOnlyList<TicketResponse> GetAll()
    {
        return _tickets.Select(ToResponse).ToList();
    }

    public TicketResponse? GetById(int id)
    {
        var ticket = _tickets.FirstOrDefault(t => t.Id == id);
        return ticket is null ? null : ToResponse(ticket);
    }

    public TicketResponse? Assign(int id, int assigneeUserId)
    {
        var ticket = _tickets.FirstOrDefault(t => t.Id == id);
        if (ticket is null) return null;

        ticket.AssigneeUserId = assigneeUserId;
        return ToResponse(ticket);
    }

    public TicketResponse? ChangeStatus(int id, string status)
    {
        var ticket = _tickets.FirstOrDefault(t => t.Id == id);
        if (ticket is null) return null;

        if (status == "InProgress" && ticket.AssigneeUserId is null)
        {
            throw new InvalidOperationException(
                "Нельзя перевести заявку в InProgress, пока не назначен исполнитель");
        }

        var allowed = new[] { "New", "InProgress", "Closed", "Cancelled" };
        if (!allowed.Contains(status))
        {
            throw new ArgumentException($"Недопустимый статус: {status}");
        }

        ticket.Status = status;
        return ToResponse(ticket);
    }

    private static TicketResponse ToResponse(Ticket t) => new()
    {
        Id = t.Id,
        Number = t.Number,
        Title = t.Title,
        SiteId = t.SiteId,
        Description = t.Description,
        Status = t.Status,
        AssigneeUserId = t.AssigneeUserId
    };
}