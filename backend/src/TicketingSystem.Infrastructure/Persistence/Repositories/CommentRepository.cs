using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Infrastructure.Persistence.Repositories;

public class CommentRepository(AppDbContext context) : ICommentRepository
{
    public Task<List<Comment>> GetByTicketIdAsync(Guid ticketId, CancellationToken ct = default) =>
        context.Comments.Include(c => c.Author)
            .Where(c => c.TicketId == ticketId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(ct);

    public void Add(Comment comment) => context.Comments.Add(comment);
}
