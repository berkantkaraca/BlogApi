using ExtraApi.Validators.RequestModels.PostCategories;
using FluentValidation;

namespace ExtraApi.Validators.Validators.PostCategories
{
    public class UpdatePostCategoryRequestModelValidator : AbstractValidator<UpdatePostCategoryRequestModel>
    {
        public UpdatePostCategoryRequestModelValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz Id");

            RuleFor(x => x.PostId)
                .GreaterThan(0).WithMessage("Geçersiz PostId");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Geçersiz CategoryId");
        }
    }
}
