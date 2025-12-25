using ExtraApi.Validators.RequestModels.PostTags;
using FluentValidation;

namespace ExtraApi.Validators.Validators.PostTags
{
    public class CreatePostTagRequestModelValidator : AbstractValidator<CreatePostTagRequestModel>
    {
        public CreatePostTagRequestModelValidator()
        {
            RuleFor(x => x.PostId)
                .GreaterThan(0).WithMessage("Geçersiz PostId");

            RuleFor(x => x.TagId)
                .GreaterThan(0).WithMessage("Geçersiz TagId");
        }
    }
}
