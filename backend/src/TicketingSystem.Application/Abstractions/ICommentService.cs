using TicketingSystem.Application.Dtos;

namespace TicketingSystem.Application.Abstractions;

public interface ICommentService
{
    Task<List<CommentDto>> GetByTicketAsync(Guid ticketId, CancellationToken ct = default);
    Task<CommentDto> CreateAsync(Guid ticketId, Guid authorId, CreateCommentRequest request, CancellationToken ct = default);
}
