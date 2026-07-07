namespace TicketingSystem.Application.Dtos;

public record CommentDto(Guid Id, string Body, DateTime CreatedAt, Guid AuthorId, string AuthorName, Guid TicketId);

public record CreateCommentRequest(string Body);
