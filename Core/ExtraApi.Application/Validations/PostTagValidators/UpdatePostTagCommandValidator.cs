using ExtraApi.Application.Mediator.Commands.PostTagCommands;
using FluentValidation;

namespace ExtraApi.Application.Validations.PostTagValidators
{
    public class UpdatePostTagCommandValidator : AbstractValidator<UpdatePostTagCommand>
    {
        public UpdatePostTagCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz Id");

            RuleFor(x => x.PostId)
                .GreaterThan(0).WithMessage("Geçersiz PostId");

            RuleFor(x => x.TagId)
                .GreaterThan(0).WithMessage("Geçersiz TagId");
        }
    }
}
