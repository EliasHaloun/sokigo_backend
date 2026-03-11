using Sokigo.Notes.Application.MaintenanceNotes.Dto;
using Sokigo.Notes.Application.MaintenanceNotes.Models;
using Sokigo.Notes.Domain.Entities;
using Sokigo.Notes.Domain.Infrastructure;
using Sokigo.Notes.Infrastructure;
using MediatR;

namespace Sokigo.Notes.Application.MaintenanceNotes.Commands;

public record CreateNoteCommand(CreateNoteDto Dto) : IRequest<NoteModel>;

public class CreateNoteHandler : IRequestHandler<CreateNoteCommand, NoteModel>
{
    readonly IMaintenanceNoteRepository m_Repository;
    readonly IUnitOfWork m_UnitOfWork;

    public CreateNoteHandler(IMaintenanceNoteRepository repository, IUnitOfWork unitOfWork)
    {
        m_Repository = repository;
        m_UnitOfWork = unitOfWork;
    }

    public async Task<NoteModel> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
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
            var added = await m_Repository.AddNoteAsync(note);

            m_UnitOfWork.SaveAndCommit();

            return new NoteModel(added.Id, added.Title, added.Description, added.Status, added.CreatedAt);
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to create note", ex);
        }
    }
}
