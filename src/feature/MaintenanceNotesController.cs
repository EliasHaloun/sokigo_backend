using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sokigo.Notes.Application.MaintenanceNotes.Commands;
using Sokigo.Notes.Application.MaintenanceNotes.Dto;
using Sokigo.Notes.WebApi;
using Sokigo.Notes.WebApi.Controllers;

namespace Sokigo.Notes.WebApi.Controllers;

public class MaintenanceNotesController : MediatRController
{
    [Authorize(Policy = Permissions.Planner)]
    [HttpPost("api/maintenance-notes")]
    public async Task<IActionResult> CreateMaintenanceNote(
        [FromBody] CreateNoteDto dto,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new CreateNoteCommand(dto), cancellationToken);

        return Ok(result);
    }
}

