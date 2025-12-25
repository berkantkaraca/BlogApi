using ExtraApi.Application.Mediator.Commands.PostCategoryCommands;
using FluentValidation;

namespace ExtraApi.Application.Validations.PostCategoryValidators
{
    public class CreatePostCategoryCommandValidator : AbstractValidator<CreatePostCategoryCommand>
    {
        public CreatePostCategoryCommandValidator()
        {
            RuleFor(x => x.PostId)
                .GreaterThan(0).WithMessage("Geçersiz PostId");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Geçersiz CategoryId");
        }
    }
}
