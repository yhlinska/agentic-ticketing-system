using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Common;
using TicketingSystem.Application.Dtos;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Services;

public class TeamService(ITeamRepository teamRepository, IUnitOfWork unitOfWork) : ITeamService
{
    public async Task<List<TeamDto>> GetAllAsync(CancellationToken ct = default)
    {
        var teams = await teamRepository.GetAllAsync(ct);
        return teams.Select(t => new TeamDto(t.Id, t.Name)).ToList();
    }

    public async Task<TeamDto> CreateAsync(CreateTeamRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationAppException("Team name is required.");

        var now = DateTime.UtcNow;
        var team = new Team { Id = Guid.NewGuid(), Name = request.Name, CreatedAt = now, ModifiedAt = now };
        teamRepository.Add(team);
        await unitOfWork.SaveChangesAsync(ct);
        return new TeamDto(team.Id, team.Name);
    }
}
