using ExtraApi.Validators.RequestModels.Tags;
using FluentValidation;

namespace ExtraApi.Validators.Validators.Tags
{
    public class CreateTagRequestModelValidator : AbstractValidator<CreateTagRequestModel>
    {
        public CreateTagRequestModelValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name boş olamaz")
                .MaximumLength(50).WithMessage("Name en fazla 50 karakter olabilir");
        }
    }
}
