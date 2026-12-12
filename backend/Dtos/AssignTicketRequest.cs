using System.ComponentModel.DataAnnotations;

namespace EmergencyRequests.Dtos;

public class AssignTicketRequest
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "assigneeUserId должен быть больше 0")]
    public int AssigneeUserId { get; set; }
}