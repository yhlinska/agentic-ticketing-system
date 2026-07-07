using TicketingSystem.Domain.Enums;

namespace TicketingSystem.Application.Dtos;

public class TicketFilter
{
    public TicketType? Type { get; set; }
    public Guid? EpicId { get; set; }
    public string? Search { get; set; }
}
