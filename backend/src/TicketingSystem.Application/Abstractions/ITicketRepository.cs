using TicketingSystem.Application.Dtos;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Abstractions;

public interface ITicketRepository
{
    Task<List<Ticket>> GetByTeamAsync(Guid teamId, TicketFilter filter, CancellationToken ct = default);
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct = default);
    void Add(Ticket ticket);
}
