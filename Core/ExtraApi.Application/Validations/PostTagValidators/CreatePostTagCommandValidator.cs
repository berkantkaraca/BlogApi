using ExtraApi.Application.Mediator.Commands.PostTagCommands;
using FluentValidation;

namespace ExtraApi.Application.Validations.PostTagValidators
{
    public class CreatePostTagCommandValidator : AbstractValidator<CreatePostTagCommand>
    {
        public CreatePostTagCommandValidator()
        {
            RuleFor(x => x.PostId)
                .GreaterThan(0).WithMessage("Geçersiz PostId");

            RuleFor(x => x.TagId)
                .GreaterThan(0).WithMessage("Geçersiz TagId");
        }
    }
}
