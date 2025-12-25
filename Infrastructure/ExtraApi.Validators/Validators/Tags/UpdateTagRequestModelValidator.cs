using ExtraApi.Validators.RequestModels.Tags;
using FluentValidation;

namespace ExtraApi.Validators.Validators.Tags
{
    public class UpdateTagRequestModelValidator : AbstractValidator<UpdateTagRequestModel>
    {
        public UpdateTagRequestModelValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz Id");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name boş olamaz")
                .MaximumLength(50).WithMessage("Name en fazla 50 karakter olabilir");
        }
    }
}
