using System.ComponentModel.DataAnnotations;

namespace EmergencyRequests.Dtos;

public class ChangeStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}