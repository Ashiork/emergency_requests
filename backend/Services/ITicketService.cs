using EmergencyRequests.Dtos;

namespace EmergencyRequests.Services;

public interface ITicketService
{
    TicketResponse Create(CreateTicketRequest request);
    IReadOnlyList<TicketResponse> GetAll();
    TicketResponse? GetById(int id);
    TicketResponse? Assign(int id, int assigneeUserId);
    TicketResponse? ChangeStatus(int id, string status);
}