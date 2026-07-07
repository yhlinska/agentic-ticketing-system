using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Dtos;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Infrastructure.Persistence.Repositories;

public class TicketRepository(AppDbContext context) : ITicketRepository
{
    public async Task<List<Ticket>> GetByTeamAsync(Guid teamId, TicketFilter filter, CancellationToken ct = default)
    {
        var query = context.Tickets
            .Include(t => t.Epic)
            .Include(t => t.CreatedBy)
            .Where(t => t.TeamId == teamId);

        if (filter.Type is not null)
            query = query.Where(t => t.Type == filter.Type);

        if (filter.EpicId is not null)
            query = query.Where(t => t.EpicId == filter.EpicId);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(search));
        }

        return await query.OrderByDescending(t => t.ModifiedAt).ToListAsync(ct);
    }

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.Tickets.Include(t => t.Epic).Include(t => t.CreatedBy).FirstOrDefaultAsync(t => t.Id == id, ct);

    public void Add(Ticket ticket) => context.Tickets.Add(ticket);
}
