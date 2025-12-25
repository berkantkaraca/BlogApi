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

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title boş olamaz")
                .MaximumLength(200).WithMessage("Title en fazla 200 karakter olabilir");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content boş olamaz");

            RuleFor(x => x.Excerpt)
                .MaximumLength(500).WithMessage("Excerpt en fazla 500 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Excerpt));

            RuleFor(x => x.PostStatus)
                .IsInEnum().WithMessage("Geçersiz PostStatus değeri");
        }
    }
}
