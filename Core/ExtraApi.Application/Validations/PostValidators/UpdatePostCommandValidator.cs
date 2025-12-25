using ExtraApi.Application.Mediator.Commands.PostCommands;
using ExtraApi.Domain.Enums;
using FluentValidation;

namespace ExtraApi.Application.Validations.PostValidators
{
    public class UpdatePostCommandValidator : AbstractValidator<UpdatePostCommands>
    {
        public UpdatePostCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz Id");

            // Draft için Title opsiyonel, Published için zorunlu
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Published durumda Title boş olamaz")
                .When(x => x.PostStatus == PostStatus.Published);

            RuleFor(x => x.Title)
                .MaximumLength(200).WithMessage("Title en fazla 200 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Title));

            // Draft için Content opsiyonel, Published için zorunlu
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Published durumda Content boş olamaz")
                .When(x => x.PostStatus == PostStatus.Published);

            RuleFor(x => x.Excerpt)
                .MaximumLength(500).WithMessage("Excerpt en fazla 500 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Excerpt));

            RuleFor(x => x.PostStatus)
                .IsInEnum().WithMessage("Geçersiz PostStatus değeri");
        }
    }
}
