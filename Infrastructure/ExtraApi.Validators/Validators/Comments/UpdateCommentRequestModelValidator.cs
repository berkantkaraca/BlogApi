using ExtraApi.Validators.RequestModels.Comments;
using FluentValidation;

namespace ExtraApi.Validators.Validators.Comments
{
    public class UpdateCommentRequestModelValidator : AbstractValidator<UpdateCommentRequestModel>
    {
        public UpdateCommentRequestModelValidator()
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
