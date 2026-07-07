using TicketingSystem.Domain.Enums;

namespace TicketingSystem.Domain.Entities;

public class Ticket
{
    public Guid Id { get; set; }
    public TicketType Type { get; set; }
    public TicketState State { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public Guid CreatedByUserId { get; set; }
    public Guid TeamId { get; set; }
    public Guid? EpicId { get; set; } // nullable: Epic is optional per spec (Epic nav property is nullable)

    public User CreatedBy { get; set; } = null!;
    public Team Team { get; set; } = null!;
    public Epic? Epic { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
