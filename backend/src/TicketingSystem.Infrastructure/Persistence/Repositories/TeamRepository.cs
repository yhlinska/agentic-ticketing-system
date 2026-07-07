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

    public void Add(Team team) => context.Teams.Add(team);
}
