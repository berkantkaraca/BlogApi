using ExtraApi.Validators.RequestModels.PostCategories;
using FluentValidation;

namespace ExtraApi.Validators.Validators.PostCategories
{
    public class CreatePostCategoryRequestModelValidator : AbstractValidator<CreatePostCategoryRequestModel>
    {
        public CreatePostCategoryRequestModelValidator()
        {
            RuleFor(x => x.PostId)
                .GreaterThan(0).WithMessage("Geçersiz PostId");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Geçersiz CategoryId");
        }
    }
}
