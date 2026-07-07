namespace TicketingSystem.Application.Dtos;

public record TeamDto(Guid Id, string Name);

public record CreateTeamRequest(string Name);

public record EpicDto(Guid Id, string Title, string? Description, Guid TeamId);

public record CreateEpicRequest(string Title, string? Description);
