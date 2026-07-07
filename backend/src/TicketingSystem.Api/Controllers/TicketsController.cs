using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketingSystem.Api.Authorization;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Dtos;
using TicketingSystem.Domain.Enums;

namespace TicketingSystem.Api.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize]
public class TicketsController(ITicketService ticketService, CurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TicketDto>>> GetByTeam(
        [FromQuery] Guid teamId,
        [FromQuery] TicketType? type,
        [FromQuery] Guid? epicId,
        [FromQuery] string? search,
        CancellationToken ct)
    {
        var filter = new TicketFilter { Type = type, EpicId = epicId, Search = search };
        return Ok(await ticketService.GetByTeamAsync(teamId, filter, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TicketDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await ticketService.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<TicketDto>> Create(CreateTicketRequest request, CancellationToken ct) =>
        Ok(await ticketService.CreateAsync(currentUser.UserId, request, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TicketDto>> Update(Guid id, UpdateTicketRequest request, CancellationToken ct) =>
        Ok(await ticketService.UpdateAsync(id, request, ct));

    [HttpPatch("{id:guid}/state")]
    public async Task<ActionResult<TicketDto>> UpdateState(Guid id, UpdateTicketStateRequest request, CancellationToken ct) =>
        Ok(await ticketService.UpdateStateAsync(id, request, ct));
}
