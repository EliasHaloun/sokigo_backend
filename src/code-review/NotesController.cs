using Sokigo.Notes.Application.MaintenanceNotes.Commands;
using Sokigo.Notes.Application.MaintenanceNotes.Dto;
using Sokigo.Notes.Application.MaintenanceNotes.Queries;
using Sokigo.Notes.WebApi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Sokigo.Notes.WebApi.Controllers;

[ApiController]
[Route("api/maintenance-notes")]
public class NotesController : MediatRController
{
    // FIX: Use policy constant instead of hardcoded role string (AGENTS.md).
    [Authorize(Policy = Permissions.Planner)]
    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto dto, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new CreateNoteCommand(dto), cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    // FIX: Use Authorize(Policy = Permissions.Planner) instead of Roles = "Planner" (AGENTS.md).
    [Authorize(Policy = Permissions.Planner)]
    public async Task<IActionResult> GetNotes([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetNotesQuery(status), cancellationToken);
        return Ok(result);
    }

    // FIX: Controller must be thin — delegate to command handler instead of inline logic (AGENTS.md).
    [Authorize(Policy = Permissions.Planner)]
    [HttpPost("duplicate")]
    public async Task<IActionResult> DuplicateNote([FromQuery] Guid sourceId, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new DuplicateNoteCommand(sourceId), cancellationToken);
        return Ok(result);
    }
}
