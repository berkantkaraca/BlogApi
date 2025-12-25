using ExtraApi.Validators.RequestModels.Categories;
using FluentValidation;

namespace ExtraApi.Validators.Validators.Categories
{
    public class CreateCategoryRequestModelValidator : AbstractValidator<CreateCategoryRequestModel>
    {
        public CreateCategoryRequestModelValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name boş olamaz")
                .MaximumLength(100).WithMessage("Name en fazla 100 karakter olabilir");
        }
    }
}
