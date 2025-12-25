using ExtraApi.Validators.RequestModels.Comments;
using FluentValidation;

namespace ExtraApi.Validators.Validators.Comments
{
    public class CreateCommentRequestModelValidator : AbstractValidator<CreateCommentRequestModel>
    {
        public CreateCommentRequestModelValidator()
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
