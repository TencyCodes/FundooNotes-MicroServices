using CollaborationService.Application.DTOs;
using FluentValidation;

namespace CollaborationService.Application.Validators;

public class AddCollaboratorValidator : AbstractValidator<AddCollaboratorDto>
{
    public AddCollaboratorValidator()
    {
        RuleFor(x => x.NoteId)
            .NotEmpty();

        RuleFor(x => x.CollaboratorUserId)
            .NotEmpty()
            .WithMessage("Collaborator cannot be empty");
    }
}
