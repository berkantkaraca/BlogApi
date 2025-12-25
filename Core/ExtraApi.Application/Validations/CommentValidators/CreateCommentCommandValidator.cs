using ExtraApi.Application.Mediator.Commands.CommentCommands;
using FluentValidation;

namespace ExtraApi.Application.Validations.CommentValidators
{
    public class CreateCommentCommandValidator : AbstractValidator<CreateCommentCommand>
    {
        public CreateCommentCommandValidator()
        {
            RuleFor(x => x.PostId)
                .GreaterThan(0).WithMessage("Geçersiz PostId");

            RuleFor(x => x.AuthorName)
                .NotEmpty().WithMessage("AuthorName boş olamaz")
                .MaximumLength(100).WithMessage("AuthorName en fazla 100 karakter olabilir");

            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Text boş olamaz");
        }
    }
}
