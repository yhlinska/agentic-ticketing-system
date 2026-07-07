using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Infrastructure.Persistence.Repositories;

public class EpicRepository(AppDbContext context) : IEpicRepository
{
    public Task<List<Epic>> GetByTeamIdAsync(Guid teamId, CancellationToken ct = default) =>
        context.Epics.Where(e => e.TeamId == teamId).OrderBy(e => e.Title).ToListAsync(ct);

    public Task<Epic?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.Epics.FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<Dictionary<Guid, int>> GetTicketCountsByTeamAsync(Guid teamId, CancellationToken ct = default) =>
        await context.Tickets
            .Where(t => t.TeamId == teamId && t.EpicId != null)
            .GroupBy(t => t.EpicId!.Value)
            .Select(g => new { EpicId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.EpicId, g => g.Count, ct);

    public void Add(Epic epic) => context.Epics.Add(epic);

    public void Remove(Epic epic) => context.Epics.Remove(epic);
}
