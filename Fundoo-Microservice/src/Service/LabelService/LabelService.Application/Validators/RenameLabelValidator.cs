using FluentValidation;
using LabelService.Application.DTOs;

namespace LabelService.Application.Validators;

public class RenameLabelValidator : AbstractValidator<RenameLabelDto>
{
    public RenameLabelValidator()
    {
        RuleFor(x => x.LabelId).NotEmpty();
        RuleFor(x => x.NewName).NotEmpty();
    }
}