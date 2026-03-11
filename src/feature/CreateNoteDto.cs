namespace Sokigo.Notes.Application.MaintenanceNotes.Dto;

public class CreateNoteDto
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public required string Status { get; set; }
}
