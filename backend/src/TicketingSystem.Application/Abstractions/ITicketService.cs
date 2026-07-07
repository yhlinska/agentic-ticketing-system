using TicketingSystem.Application.Dtos;

namespace TicketingSystem.Application.Abstractions;

public interface ITicketService
{
    Task<List<TicketDto>> GetByTeamAsync(Guid teamId, TicketFilter filter, CancellationToken ct = default);
    Task<TicketDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<TicketDto> CreateAsync(Guid createdByUserId, CreateTicketRequest request, CancellationToken ct = default);
    Task<TicketDto> UpdateAsync(Guid id, UpdateTicketRequest request, CancellationToken ct = default);
    Task<TicketDto> UpdateStateAsync(Guid id, UpdateTicketStateRequest request, CancellationToken ct = default);
}
