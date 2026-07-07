using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Abstractions;

public interface ITeamRepository
{
    Task<List<Team>> GetAllAsync(CancellationToken ct = default);
    Task<Team?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Dictionary<Guid, int>> GetTicketCountsAsync(CancellationToken ct = default);
    Task<Dictionary<Guid, int>> GetEpicCountsAsync(CancellationToken ct = default);
    void Add(Team team);
    void Remove(Team team);
}
