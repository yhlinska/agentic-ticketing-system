namespace TicketingSystem.Domain.Entities;

public class Comment
{
    public Guid Id { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public Guid AuthorId { get; set; }
    public Guid TicketId { get; set; }

    public User Author { get; set; } = null!;
    public Ticket Ticket { get; set; } = null!;
}
