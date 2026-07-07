using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Infrastructure.Persistence.Repositories;

public class TeamRepository(AppDbContext context) : ITeamRepository
{
    public Task<List<Team>> GetAllAsync(CancellationToken ct = default) =>
        context.Teams.OrderBy(t => t.Name).ToListAsync(ct);

    public Task<Team?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        context.Teams.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<Dictionary<Guid, int>> GetTicketCountsAsync(CancellationToken ct = default) =>
        await context.Tickets
            .GroupBy(t => t.TeamId)
            .Select(g => new { TeamId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.TeamId, g => g.Count, ct);

    public async Task<Dictionary<Guid, int>> GetEpicCountsAsync(CancellationToken ct = default) =>
        await context.Epics
            .GroupBy(e => e.TeamId)
            .Select(g => new { TeamId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.TeamId, g => g.Count, ct);

    public void Add(Team team) => context.Teams.Add(team);

    public void Remove(Team team) => context.Teams.Remove(team);
}
