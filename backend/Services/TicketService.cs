using EmergencyRequests.Data;
using EmergencyRequests.Dtos;
using EmergencyRequests.Models;
using Microsoft.EntityFrameworkCore;

namespace EmergencyRequests.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _db;

    public TicketService(AppDbContext db)
    {
        _db = db;
    }

    public TicketResponse Create(CreateTicketRequest request)
    {
        var creatorId = _db.Users.Select(u => u.Id).FirstOrDefault();
        if (creatorId == 0)
        {
            var user = new User
            {
                Login = "dispatcher",
                Password = "temp",
                Name = "Анна",
                Surname = "Иванова",
                RoleId = 1
            };
            _db.Users.Add(user);
            _db.SaveChanges();
            creatorId = user.Id;
        }

        var siteExists = _db.Sites.Any(s => s.Id == request.SiteId);
        if (!siteExists)
        {
            var site = new Site { Name = $"Объект #{request.SiteId}" };
            _db.Sites.Add(site);
            _db.SaveChanges();
            request.SiteId = site.Id;
        }

        var newStatus = _db.Statuses.FirstOrDefault(s => s.Code == "New");
        if (newStatus is null)
            throw new InvalidOperationException("Статус New не найден в справочнике");

        var ticket = new Ticket
        {
            Number = $"AVR-2026-{(_db.Tickets.Count() + 1):D4}",
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            StatusId = newStatus.Id,
            SiteId = request.SiteId,
            CreatedByUserId = creatorId,
            AssigneeUserId = null,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        _db.Tickets.Add(ticket);
        _db.SaveChanges();
        _db.Entry(ticket).Reference(t => t.Status).Load();

        return ToResponse(ticket);
    }

    public IReadOnlyList<TicketResponse> GetAll()
    {
        return _db.Tickets
            .Include(t => t.Status)
            .OrderByDescending(t => t.CreatedAt)
            .AsEnumerable()
            .Select(ToResponse)
            .ToList();
    }

    public TicketResponse? GetById(int id)
    {
        var ticket = _db.Tickets
            .Include(t => t.Status)
            .FirstOrDefault(t => t.Id == id);

        return ticket is null ? null : ToResponse(ticket);
    }

    public TicketResponse? Assign(int id, int assigneeUserId)
    {
        var ticket = _db.Tickets
            .Include(t => t.Status)
            .FirstOrDefault(t => t.Id == id);

        if (ticket is null) return null;

        var statusCode = ticket.Status?.Code;
        if (statusCode == "Cancelled" || statusCode == "Closed")
        {
            throw new InvalidOperationException(
                $"Нельзя назначить исполнителя: заявка в статусе {statusCode}");
        }

        ticket.AssigneeUserId = assigneeUserId;
        ticket.UpdatedAt = DateTimeOffset.UtcNow;
        _db.SaveChanges();

        return ToResponse(ticket);
    }

    public TicketResponse? ChangeStatus(int id, string statusCode)
    {
        var ticket = _db.Tickets
            .Include(t => t.Status)
            .FirstOrDefault(t => t.Id == id);

        if (ticket is null) return null;

        if (statusCode == "InProgress" && ticket.AssigneeUserId is null)
        {
            throw new InvalidOperationException(
                "Нельзя перевести заявку в InProgress, пока не назначен исполнитель");
        }

        var status = _db.Statuses.FirstOrDefault(s => s.Code == statusCode);
        if (status is null)
        {
            throw new ArgumentException($"Недопустимый статус: {statusCode}");
        }

        ticket.StatusId = status.Id;
        ticket.UpdatedAt = DateTimeOffset.UtcNow;
        _db.SaveChanges();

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
        Status = t.Status?.Code ?? "New",
        AssigneeUserId = t.AssigneeUserId
    };
}