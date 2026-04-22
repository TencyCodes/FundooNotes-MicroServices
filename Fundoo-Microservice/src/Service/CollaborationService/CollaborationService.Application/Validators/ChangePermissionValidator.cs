using CollaborationService.Application.DTOs;
using FluentValidation;

namespace CollaborationService.Application.Validators;

public class ChangePermissionValidator : AbstractValidator<ChangePermissionDto>
{
    public ChangePermissionValidator()
    {
        RuleFor(x => x.NoteId).NotEmpty();
        RuleFor(x => x.CollaboratorUserId).NotEmpty();
    }
}
