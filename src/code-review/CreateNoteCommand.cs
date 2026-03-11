using Sokigo.Notes.Application.MaintenanceNotes.Dto;
using Sokigo.Notes.Application.MaintenanceNotes.Models;
using MediatR;

namespace Sokigo.Notes.Application.MaintenanceNotes.Commands;

// FIX: Command record in its own file.
public record CreateNoteCommand(CreateNoteDto Dto) : IRequest<NoteModel>;
