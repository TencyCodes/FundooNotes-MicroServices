using FluentValidation;
using NotesService.Application.DTOs;

namespace NotesService.Application.Validators;

public class UpdateNoteValidator : AbstractValidator<UpdateNoteDto>
{
    public UpdateNoteValidator()
    {
        RuleFor(x => x.NoteId)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty();

        RuleFor(x => x.Content)
            .NotEmpty();
    }
}
