using Sokigo.Notes.Application.MaintenanceNotes.Dto;
using Sokigo.Notes.Application.MaintenanceNotes.Models;
using MediatR;

namespace Sokigo.Notes.Application.MaintenanceNotes.Commands;

// TODO: Complete this record — what should it wrap, and what should it return?
public record CreateNoteCommand(/* ... */) : IRequest<NoteModel>;
