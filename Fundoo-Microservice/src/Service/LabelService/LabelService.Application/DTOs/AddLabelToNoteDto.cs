namespace LabelService.Application.DTOs;

public record AddLabelToNoteDto(Guid NoteId, Guid LabelId);