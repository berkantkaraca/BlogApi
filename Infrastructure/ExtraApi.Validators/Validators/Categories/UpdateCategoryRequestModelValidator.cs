using ExtraApi.Validators.RequestModels.Categories;
using FluentValidation;

namespace ExtraApi.Validators.Validators.Categories
{
    public class UpdateCategoryRequestModelValidator : AbstractValidator<UpdateCategoryRequestModel>
    {
        public UpdateCategoryRequestModelValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz Id");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name boş olamaz")
                .MaximumLength(100).WithMessage("Name en fazla 100 karakter olabilir");
        }
    }
}
