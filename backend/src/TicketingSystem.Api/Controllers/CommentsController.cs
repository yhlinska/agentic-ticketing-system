using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketingSystem.Api.Authorization;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Dtos;

namespace TicketingSystem.Api.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:guid}/comments")]
[Authorize]
public class CommentsController(ICommentService commentService, CurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CommentDto>>> GetByTicket(Guid ticketId, CancellationToken ct) =>
        Ok(await commentService.GetByTicketAsync(ticketId, ct));

    [HttpPost]
    public async Task<ActionResult<CommentDto>> Create(Guid ticketId, CreateCommentRequest request, CancellationToken ct) =>
        Ok(await commentService.CreateAsync(ticketId, currentUser.UserId, request, ct));
}
