using ExtraApi.Application.Mediator.Commands.TagCommands;
using FluentValidation;

namespace ExtraApi.Application.Validations.TagValidators
{
    public class UpdateTagCommandValidator : AbstractValidator<UpdateTagCommand>
    {
        public UpdateTagCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz Id");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name boş olamaz")
                .MaximumLength(50).WithMessage("Name en fazla 50 karakter olabilir");
        }
    }
}
