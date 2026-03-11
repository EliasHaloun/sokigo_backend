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
    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto dto, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new CreateNoteCommand(dto), cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Planner")]
    public async Task<IActionResult> GetNotes([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetNotesQuery(status), cancellationToken);
        return Ok(result);
    }

    [HttpPost("duplicate")]
    public async Task<IActionResult> DuplicateNote([FromQuery] Guid sourceId, CancellationToken cancellationToken)
    {
        var source = await Mediator.Send(new GetNoteByIdQuery(sourceId), cancellationToken);
        var dto = new CreateNoteDto
        {
            Title = source.Title + " (copy)",
            Description = source.Description,
            Status = "open",
        };
        var result = await Mediator.Send(new CreateNoteCommand(dto), cancellationToken);
        return Ok(result);
    }
}
