using System.ComponentModel.DataAnnotations;

namespace EmergencyRequests.Dtos;

public class CreateTicketRequest
{
    [Required(ErrorMessage = "Тема обязательна")]
    [MinLength(5, ErrorMessage = "Тема должна быть от 5 до 80 символов")]
    [MaxLength(80, ErrorMessage = "Тема должна быть от 5 до 80 символов")]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "siteId должен быть целым числом больше 0")]
    public int SiteId { get; set; }

    [Required(ErrorMessage = "Описание обязательно")]
    [MinLength(10, ErrorMessage = "Описание должно быть от 10 до 500 символов")]
    [MaxLength(500, ErrorMessage = "Описание должно быть от 10 до 500 символов")]
    public string Description { get; set; } = string.Empty;
}