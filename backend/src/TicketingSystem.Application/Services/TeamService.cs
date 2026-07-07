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
        var ticketCounts = await teamRepository.GetTicketCountsAsync(ct);
        var epicCounts = await teamRepository.GetEpicCountsAsync(ct);
        return teams.Select(t => ToDto(t, ticketCounts, epicCounts)).ToList();
    }

    public async Task<TeamDto> CreateAsync(CreateTeamRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationAppException("Team name is required.");

        var now = DateTime.UtcNow;
        var team = new Team { Id = Guid.NewGuid(), Name = request.Name, CreatedAt = now, ModifiedAt = now };
        teamRepository.Add(team);
        await unitOfWork.SaveChangesAsync(ct);
        return new TeamDto(team.Id, team.Name, 0, 0, team.ModifiedAt);
    }

    public async Task<TeamDto> UpdateAsync(Guid id, UpdateTeamRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationAppException("Team name is required.");

        var team = await teamRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundAppException("Team not found.");

        team.Name = request.Name;
        team.ModifiedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        var ticketCounts = await teamRepository.GetTicketCountsAsync(ct);
        var epicCounts = await teamRepository.GetEpicCountsAsync(ct);
        return ToDto(team, ticketCounts, epicCounts);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var team = await teamRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundAppException("Team not found.");

        teamRepository.Remove(team);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static TeamDto ToDto(Team team, Dictionary<Guid, int> ticketCounts, Dictionary<Guid, int> epicCounts) =>
        new(
            team.Id,
            team.Name,
            ticketCounts.GetValueOrDefault(team.Id),
            epicCounts.GetValueOrDefault(team.Id),
            team.ModifiedAt);
}
