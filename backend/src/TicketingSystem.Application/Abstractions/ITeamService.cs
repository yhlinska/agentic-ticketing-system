using TicketingSystem.Application.Dtos;

namespace TicketingSystem.Application.Abstractions;

public interface ITeamService
{
    Task<List<TeamDto>> GetAllAsync(CancellationToken ct = default);
    Task<TeamDto> CreateAsync(CreateTeamRequest request, CancellationToken ct = default);
}
