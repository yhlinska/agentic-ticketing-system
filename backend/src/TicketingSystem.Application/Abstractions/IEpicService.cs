using TicketingSystem.Application.Dtos;

namespace TicketingSystem.Application.Abstractions;

public interface IEpicService
{
    Task<List<EpicDto>> GetByTeamAsync(Guid teamId, CancellationToken ct = default);
    Task<EpicDto> CreateAsync(Guid teamId, CreateEpicRequest request, CancellationToken ct = default);
    Task<EpicDto> UpdateAsync(Guid teamId, Guid epicId, UpdateEpicRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid teamId, Guid epicId, CancellationToken ct = default);
}
