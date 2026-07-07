using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Abstractions;

public interface ICommentRepository
{
    Task<List<Comment>> GetByTicketIdAsync(Guid ticketId, CancellationToken ct = default);
    void Add(Comment comment);
}
