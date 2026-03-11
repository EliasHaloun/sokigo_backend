using Sokigo.Notes.Application.MaintenanceNotes.Models;
using Sokigo.Notes.Domain.Infrastructure;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Sokigo.Notes.Application.MaintenanceNotes.Queries;

// FIX: Handler file contains only the handler class, not the query record (AGENTS.md).
public class GetNotesHandler : IRequestHandler<GetNotesQuery, IReadOnlyList<NoteModel>>
{
    readonly IMaintenanceNoteRepository m_Repository;
    readonly ILogger<GetNotesHandler> m_Logger;

    public GetNotesHandler(IMaintenanceNoteRepository repository, ILogger<GetNotesHandler> logger)
    {
        m_Repository = repository;
        m_Logger = logger;
    }

    public async Task<IReadOnlyList<NoteModel>> Handle(GetNotesQuery request, CancellationToken cancellationToken)
    {
        m_Logger.LogInformation("Fetching maintenance notes with filter {StatusFilter}", request.StatusFilter);

        // FIX: Use await instead of .Result — never block on async (AGENTS.md).
        var notes = await m_Repository.GetAllAsync(
            request.StatusFilter != null
                ? n => n.Status == request.StatusFilter
                : null,
            cancellationToken);

        return notes
            .Select(n => new NoteModel(n.Id, n.Title, n.Description, n.Status, n.CreatedAt))
            .ToList();
    }
}
