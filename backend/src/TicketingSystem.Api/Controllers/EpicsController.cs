using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Dtos;

namespace TicketingSystem.Api.Controllers;

[ApiController]
[Route("api/teams/{teamId:guid}/epics")]
[Authorize]
public class EpicsController(IEpicService epicService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EpicDto>>> GetByTeam(Guid teamId, CancellationToken ct) =>
        Ok(await epicService.GetByTeamAsync(teamId, ct));

    [HttpPost]
    public async Task<ActionResult<EpicDto>> Create(Guid teamId, CreateEpicRequest request, CancellationToken ct) =>
        Ok(await epicService.CreateAsync(teamId, request, ct));

    [HttpPut("{epicId:guid}")]
    public async Task<ActionResult<EpicDto>> Update(Guid teamId, Guid epicId, UpdateEpicRequest request, CancellationToken ct) =>
        Ok(await epicService.UpdateAsync(teamId, epicId, request, ct));

    [HttpDelete("{epicId:guid}")]
    public async Task<IActionResult> Delete(Guid teamId, Guid epicId, CancellationToken ct)
    {
        await epicService.DeleteAsync(teamId, epicId, ct);
        return NoContent();
    }
}
