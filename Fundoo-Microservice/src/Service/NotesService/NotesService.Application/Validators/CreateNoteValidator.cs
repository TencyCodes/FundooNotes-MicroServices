using FluentValidation;
using NotesService.Application.DTOs;

namespace NotesService.Application.Validators;

// Validates incoming create note request
public class CreateNoteValidator : AbstractValidator<CreateNoteDto>
{
    public CreateNoteValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200);

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Content is required");

        RuleFor(x => x.Color)
            .MaximumLength(20)
            .When(x => x.Color != null);
    }
}