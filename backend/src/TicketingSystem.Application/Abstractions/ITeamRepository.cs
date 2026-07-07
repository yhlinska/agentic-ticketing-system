using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Abstractions;

public interface ITeamRepository
{
    Task<List<Team>> GetAllAsync(CancellationToken ct = default);
    Task<Team?> GetByIdAsync(Guid id, CancellationToken ct = default);
    void Add(Team team);
}
