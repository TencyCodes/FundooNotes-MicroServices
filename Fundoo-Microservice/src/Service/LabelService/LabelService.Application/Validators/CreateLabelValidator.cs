using FluentValidation;
using LabelService.Application.DTOs;

namespace LabelService.Application.Validators;

public class CreateLabelValidator : AbstractValidator<CreateLabelDto>
{
    public CreateLabelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(50);
    }
}