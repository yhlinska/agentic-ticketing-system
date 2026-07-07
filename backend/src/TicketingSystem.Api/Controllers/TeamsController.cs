using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Dtos;

namespace TicketingSystem.Api.Controllers;

[ApiController]
[Route("api/teams")]
[Authorize]
public class TeamsController(ITeamService teamService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TeamDto>>> GetAll(CancellationToken ct) =>
        Ok(await teamService.GetAllAsync(ct));

    [HttpPost]
    public async Task<ActionResult<TeamDto>> Create(CreateTeamRequest request, CancellationToken ct) =>
        Ok(await teamService.CreateAsync(request, ct));
}
