using ExtraApi.Application.Mediator.Commands.CommentCommands;
using FluentValidation;

namespace ExtraApi.Application.Validations.CommentValidators
{
    public class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
    {
        public UpdateCommentCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz Id");

            RuleFor(x => x.AuthorName)
                .NotEmpty().WithMessage("AuthorName boş olamaz")
                .MaximumLength(100).WithMessage("AuthorName en fazla 100 karakter olabilir");

            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Text boş olamaz");

            RuleFor(x => x.CommentApproveStatus)
                .IsInEnum().WithMessage("Geçersiz CommentApproveStatus değeri");
        }
    }
}
