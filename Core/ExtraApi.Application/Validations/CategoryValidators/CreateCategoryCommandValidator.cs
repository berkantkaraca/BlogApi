using ExtraApi.Application.Mediator.Commands.CategoryCommands;
using FluentValidation;

namespace ExtraApi.Application.Validations.CategoryValidators
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name boş olamaz")
                .MaximumLength(100).WithMessage("Name en fazla 100 karakter olabilir");
        }
    }
}
