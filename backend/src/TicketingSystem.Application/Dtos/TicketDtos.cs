using TicketingSystem.Domain.Enums;

namespace TicketingSystem.Application.Dtos;

public record TicketDto(
    Guid Id,
    TicketType Type,
    TicketState State,
    string Title,
    string Body,
    DateTime CreatedAt,
    DateTime ModifiedAt,
    Guid TeamId,
    Guid? EpicId,
    string? EpicTitle,
    Guid CreatedByUserId,
    string CreatedByName);

public record CreateTicketRequest(TicketType Type, string Title, string Body, Guid TeamId, Guid? EpicId);

public record UpdateTicketRequest(TicketType Type, string Title, string Body, Guid? EpicId);

public record UpdateTicketStateRequest(TicketState State);
