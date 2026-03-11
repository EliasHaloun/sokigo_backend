using Sokigo.Notes.Application.MaintenanceNotes.Models;
using MediatR;

namespace Sokigo.Notes.Application.MaintenanceNotes.Queries;

// FIX: One class per file — query record in its own file, never combine with handler (AGENTS.md).
public record GetNotesQuery(string? StatusFilter) : IRequest<IReadOnlyList<NoteModel>>;
