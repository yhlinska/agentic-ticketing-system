namespace TicketingSystem.Application.Dtos;

public record TeamDto(Guid Id, string Name, int TicketCount, int EpicCount, DateTime ModifiedAt);

public record CreateTeamRequest(string Name);

public record UpdateTeamRequest(string Name);

public record EpicDto(Guid Id, string Title, string? Description, Guid TeamId, int TicketCount, DateTime ModifiedAt);

public record CreateEpicRequest(string Title, string? Description);

public record UpdateEpicRequest(string Title, string? Description);
