namespace EmergencyRequests.Models;

public class Status
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public List<Ticket> Tickets { get; set; } = new();
}