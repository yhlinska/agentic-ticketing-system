using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Common;
using TicketingSystem.Application.Dtos;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Services;

public class CommentService(
    ICommentRepository commentRepository,
    ITicketRepository ticketRepository,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork) : ICommentService
{
    public async Task<List<CommentDto>> GetByTicketAsync(Guid ticketId, CancellationToken ct = default)
    {
        var comments = await commentRepository.GetByTicketIdAsync(ticketId, ct);
        return comments.Select(ToDto).ToList();
    }

    public async Task<CommentDto> CreateAsync(Guid ticketId, Guid authorId, CreateCommentRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Body))
            throw new ValidationAppException("Comment body is required.");

        _ = await ticketRepository.GetByIdAsync(ticketId, ct)
            ?? throw new NotFoundAppException("Ticket not found.");

        var author = await userRepository.GetByIdAsync(authorId, ct)
            ?? throw new NotFoundAppException("User not found.");

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            Body = request.Body,
            CreatedAt = DateTime.UtcNow,
            AuthorId = authorId,
            TicketId = ticketId
        };
        commentRepository.Add(comment);
        await unitOfWork.SaveChangesAsync(ct);

        comment.Author = author;
        return ToDto(comment);
    }

    private static CommentDto ToDto(Comment c) => new(c.Id, c.Body, c.CreatedAt, c.AuthorId, c.Author?.Name ?? string.Empty, c.TicketId);
}
