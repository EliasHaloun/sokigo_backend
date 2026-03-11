using MediatR;
using Microsoft.Extensions.Logging;
using Sokigo.Notes.Application.Exceptions;
using Sokigo.Notes.Application.MaintenanceNotes.Models;
using Sokigo.Notes.Domain.Entities;
using Sokigo.Notes.Domain.Infrastructure;
using Sokigo.Notes.Infrastructure;

namespace Sokigo.Notes.Application.MaintenanceNotes.Commands;

public class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, NoteModel>
{
    readonly IMaintenanceNoteRepository m_Repository;
    readonly IUnitOfWork m_UnitOfWork;
    readonly ILogger<CreateNoteCommandHandler> m_Logger;

    public CreateNoteCommandHandler(
        IMaintenanceNoteRepository repository,
        IUnitOfWork unitOfWork,
        ILogger<CreateNoteCommandHandler> logger)
    {
        m_Repository = repository;
        m_UnitOfWork = unitOfWork;
        m_Logger = logger;
    }

    public async Task<NoteModel> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        m_Logger.LogInformation(
            "Creating {EntityType} with Title {Title} and Status {Status}",
            nameof(MaintenanceNote),
            request.Note.Title,
            request.Note.Status);

        if (request.Note.Status is not ("open" or "resolved"))
        {
            throw new CreateObjectException($"Invalid status '{request.Note.Status}'. Expected 'open' or 'resolved'.");
        }

        m_UnitOfWork.BeginTransaction();

        try
        {
            var note = new MaintenanceNote
            {
                Id = Guid.NewGuid(),
                Title = request.Note.Title,
                Description = request.Note.Description,
                Status = request.Note.Status,
                CreatedAt = DateTime.UtcNow
            };

            var created = await m_Repository.AddNoteAsync(note, cancellationToken);

            m_UnitOfWork.SaveAndCommit();

            m_Logger.LogInformation(
                "Created {EntityType} with id {Id}",
                nameof(MaintenanceNote),
                created.Id);

            return new NoteModel(
                created.Id,
                created.Title,
                created.Description,
                created.Status,
                created.CreatedAt);
        }
        catch (Exception ex)
        {
            m_UnitOfWork.Rollback();

            m_Logger.LogError(
                ex,
                "Failed to create {EntityType} with Title {Title}",
                nameof(MaintenanceNote),
                request.Note.Title);

            throw new CreateObjectException("Failed to create maintenance note.", ex);
        }
    }
}

