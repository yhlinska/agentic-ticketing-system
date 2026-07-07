using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Abstractions;

public interface IEpicRepository
{
    Task<List<Epic>> GetByTeamIdAsync(Guid teamId, CancellationToken ct = default);
    Task<Epic?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Dictionary<Guid, int>> GetTicketCountsByTeamAsync(Guid teamId, CancellationToken ct = default);
    void Add(Epic epic);
    void Remove(Epic epic);
}
