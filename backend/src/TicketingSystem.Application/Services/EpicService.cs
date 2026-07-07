using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Common;
using TicketingSystem.Application.Dtos;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Services;

public class EpicService(IEpicRepository epicRepository, ITeamRepository teamRepository, IUnitOfWork unitOfWork) : IEpicService
{
    public async Task<List<EpicDto>> GetByTeamAsync(Guid teamId, CancellationToken ct = default)
    {
        var epics = await epicRepository.GetByTeamIdAsync(teamId, ct);
        var ticketCounts = await epicRepository.GetTicketCountsByTeamAsync(teamId, ct);
        return epics.Select(e => ToDto(e, ticketCounts)).ToList();
    }

    public async Task<EpicDto> CreateAsync(Guid teamId, CreateEpicRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ValidationAppException("Epic title is required.");

        _ = await teamRepository.GetByIdAsync(teamId, ct)
            ?? throw new NotFoundAppException("Team not found.");

        var now = DateTime.UtcNow;
        var epic = new Epic
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            TeamId = teamId,
            CreatedAt = now,
            ModifiedAt = now
        };
        epicRepository.Add(epic);
        await unitOfWork.SaveChangesAsync(ct);
        return new EpicDto(epic.Id, epic.Title, epic.Description, epic.TeamId, 0, epic.ModifiedAt);
    }

    public async Task<EpicDto> UpdateAsync(Guid teamId, Guid epicId, UpdateEpicRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ValidationAppException("Epic title is required.");

        var epic = await epicRepository.GetByIdAsync(epicId, ct)
            ?? throw new NotFoundAppException("Epic not found.");

        if (epic.TeamId != teamId)
            throw new NotFoundAppException("Epic not found.");

        epic.Title = request.Title;
        epic.Description = request.Description;
        epic.ModifiedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        var ticketCounts = await epicRepository.GetTicketCountsByTeamAsync(teamId, ct);
        return ToDto(epic, ticketCounts);
    }

    public async Task DeleteAsync(Guid teamId, Guid epicId, CancellationToken ct = default)
    {
        var epic = await epicRepository.GetByIdAsync(epicId, ct)
            ?? throw new NotFoundAppException("Epic not found.");

        if (epic.TeamId != teamId)
            throw new NotFoundAppException("Epic not found.");

        epicRepository.Remove(epic);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static EpicDto ToDto(Epic epic, Dictionary<Guid, int> ticketCounts) =>
        new(epic.Id, epic.Title, epic.Description, epic.TeamId, ticketCounts.GetValueOrDefault(epic.Id), epic.ModifiedAt);
}
