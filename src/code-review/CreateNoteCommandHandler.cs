using Sokigo.Notes.Application.MaintenanceNotes.Dto;
using Sokigo.Notes.Application.Exceptions;
using Sokigo.Notes.Application.MaintenanceNotes.Models;
using Sokigo.Notes.Domain.Entities;
using Sokigo.Notes.Domain.Infrastructure;
using Sokigo.Notes.Infrastructure;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Sokigo.Notes.Application.MaintenanceNotes.Commands;

public class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, NoteModel>
{
    readonly IMaintenanceNoteRepository m_Repository;
    readonly IUnitOfWork m_UnitOfWork;
    readonly ILogger<CreateNoteCommandHandler> m_Logger;

    public CreateNoteCommandHandler(IMaintenanceNoteRepository repository, IUnitOfWork unitOfWork, ILogger<CreateNoteCommandHandler> logger)
    {
        m_Repository = repository;
        m_UnitOfWork = unitOfWork;
        m_Logger = logger;
    }

    public async Task<NoteModel> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        // FIX: Command handlers must log before and after operations.
        m_Logger.LogInformation("Creating {EntityType}", nameof(MaintenanceNote));

        var dto = request.Dto;

        var note = new MaintenanceNote
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            CreatedAt = DateTime.UtcNow,
        };

        m_UnitOfWork.BeginTransaction();

        try
        {
            // FIX: Pass CancellationToken to every async call.
            var added = await m_Repository.AddNoteAsync(note, cancellationToken);

            m_UnitOfWork.SaveAndCommit();

            // FIX: Log after successful operation.
            m_Logger.LogInformation("Created {EntityType} with id {Id}", nameof(MaintenanceNote), added.Id);
            return new NoteModel(added.Id, added.Title, added.Description, added.Status, added.CreatedAt);
        }
        catch (Exception ex)
        {
            // FIX: Rollback transaction and throw domain exception instead of Exception.
            m_UnitOfWork.Rollback();
            m_Logger.LogError(ex, "Failed to create {EntityType}", nameof(MaintenanceNote));
            throw new CreateObjectException("Failed to create note", ex);
        }
    }
}
