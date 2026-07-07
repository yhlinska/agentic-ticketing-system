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
        return epics.Select(e => new EpicDto(e.Id, e.Title, e.Description, e.TeamId)).ToList();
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
        return new EpicDto(epic.Id, epic.Title, epic.Description, epic.TeamId);
    }
}
