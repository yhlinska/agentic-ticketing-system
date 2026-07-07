using TicketingSystem.Application.Dtos;

namespace TicketingSystem.Application.Abstractions;

public interface IEpicService
{
    Task<List<EpicDto>> GetByTeamAsync(Guid teamId, CancellationToken ct = default);
    Task<EpicDto> CreateAsync(Guid teamId, CreateEpicRequest request, CancellationToken ct = default);
}
