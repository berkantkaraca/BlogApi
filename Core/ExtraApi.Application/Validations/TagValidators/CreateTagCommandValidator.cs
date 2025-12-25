using ExtraApi.Application.Mediator.Commands.TagCommands;
using FluentValidation;

namespace ExtraApi.Application.Validations.TagValidators
{
    public class CreateTagCommandValidator : AbstractValidator<CreateTagCommand>
    {
        public CreateTagCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name boş olamaz")
                .MaximumLength(50).WithMessage("Name en fazla 50 karakter olabilir");
        }
    }
}
