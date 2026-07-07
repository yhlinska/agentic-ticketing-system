using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Common;
using TicketingSystem.Application.Dtos;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Services;

public class TicketService(
    ITicketRepository ticketRepository,
    IEpicRepository epicRepository,
    ITeamRepository teamRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ITicketService
{
    public async Task<List<TicketDto>> GetByTeamAsync(Guid teamId, TicketFilter filter, CancellationToken ct = default)
    {
        var tickets = await ticketRepository.GetByTeamAsync(teamId, filter, ct);
        return tickets.Select(ToDto).ToList();
    }

    public async Task<TicketDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var ticket = await ticketRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundAppException("Ticket not found.");
        return ToDto(ticket);
    }

    public async Task<TicketDto> CreateAsync(Guid createdByUserId, CreateTicketRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ValidationAppException("Title is required.");

        _ = await teamRepository.GetByIdAsync(request.TeamId, ct)
            ?? throw new NotFoundAppException("Team not found.");

        if (request.EpicId is not null)
            _ = await epicRepository.GetByIdAsync(request.EpicId.Value, ct)
                ?? throw new NotFoundAppException("Epic not found.");

        var user = await userRepository.GetByIdAsync(createdByUserId, ct)
            ?? throw new NotFoundAppException("User not found.");

        var now = DateTime.UtcNow;
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Type = request.Type,
            State = Domain.Enums.TicketState.New,
            Title = request.Title,
            Body = request.Body,
            CreatedAt = now,
            ModifiedAt = now,
            CreatedByUserId = user.Id,
            TeamId = request.TeamId,
            EpicId = request.EpicId
        };

        ticketRepository.Add(ticket);
        await unitOfWork.SaveChangesAsync(ct);

        ticket.CreatedBy = user;
        return ToDto(ticket);
    }

    public async Task<TicketDto> UpdateAsync(Guid id, UpdateTicketRequest request, CancellationToken ct = default)
    {
        var ticket = await ticketRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundAppException("Ticket not found.");

        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ValidationAppException("Title is required.");

        if (request.EpicId is not null)
            _ = await epicRepository.GetByIdAsync(request.EpicId.Value, ct)
                ?? throw new NotFoundAppException("Epic not found.");

        ticket.Type = request.Type;
        ticket.Title = request.Title;
        ticket.Body = request.Body;
        ticket.EpicId = request.EpicId;
        ticket.ModifiedAt = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(ticket);
    }

    public async Task<TicketDto> UpdateStateAsync(Guid id, UpdateTicketStateRequest request, CancellationToken ct = default)
    {
        var ticket = await ticketRepository.GetByIdAsync(id, ct)
            ?? throw new NotFoundAppException("Ticket not found.");

        // Any-to-any transitions are allowed; sequential enforcement is not required.
        ticket.State = request.State;
        ticket.ModifiedAt = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(ticket);
    }

    private static TicketDto ToDto(Ticket t) => new(
        t.Id, t.Type, t.State, t.Title, t.Body, t.CreatedAt, t.ModifiedAt,
        t.TeamId, t.EpicId, t.Epic?.Title, t.CreatedByUserId, t.CreatedBy?.Name ?? string.Empty);
}
