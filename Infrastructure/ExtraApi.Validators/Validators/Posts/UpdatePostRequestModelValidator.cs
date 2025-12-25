using ExtraApi.Domain.Enums;
using ExtraApi.Validators.RequestModels.Posts;
using FluentValidation;

namespace ExtraApi.Validators.Validators.Posts
{
    public class UpdatePostRequestModelValidator : AbstractValidator<UpdatePostRequestModel>
    {
        public UpdatePostRequestModelValidator()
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
