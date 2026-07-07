using TicketingSystem.Application.Dtos;

namespace TicketingSystem.Application.Abstractions;

public interface ITeamService
{
    Task<List<TeamDto>> GetAllAsync(CancellationToken ct = default);
    Task<TeamDto> CreateAsync(CreateTeamRequest request, CancellationToken ct = default);
    Task<TeamDto> UpdateAsync(Guid id, UpdateTeamRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
