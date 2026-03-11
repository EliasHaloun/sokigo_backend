using Sokigo.Notes.Application.MaintenanceNotes.Models;
using MediatR;

namespace Sokigo.Notes.Application.MaintenanceNotes.Commands;

public record DuplicateNoteCommand(Guid SourceId) : IRequest<NoteModel>;
