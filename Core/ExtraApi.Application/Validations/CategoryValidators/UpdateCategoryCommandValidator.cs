using ExtraApi.Application.Mediator.Commands.CategoryCommands;
using FluentValidation;

namespace ExtraApi.Application.Validations.CategoryValidators
{
    public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz Id");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name boş olamaz")
                .MaximumLength(100).WithMessage("Name en fazla 100 karakter olabilir");
        }
    }
}
