using CollaborationService.Application.DTOs;
using FluentValidation;

namespace CollaborationService.Application.Validators;

public class RemoveCollaboratorValidator : AbstractValidator<RemoveCollaboratorDto>
{
    public RemoveCollaboratorValidator()
    {
        RuleFor(x => x.NoteId)
            .NotEmpty();

        RuleFor(x => x.CollaboratorUserId)
            .NotEmpty();
    }
}
