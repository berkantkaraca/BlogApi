using ExtraApi.Application.Mediator.Commands.PostCategoryCommands;
using FluentValidation;

namespace ExtraApi.Application.Validations.PostCategoryValidators
{
    public class UpdatePostCategoryCommandValidator : AbstractValidator<UpdatePostCategoryCommand>
    {
        public UpdatePostCategoryCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz Id");

            RuleFor(x => x.PostId)
                .GreaterThan(0).WithMessage("Geçersiz PostId");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Geçersiz CategoryId");
        }
    }
}
