using ExtraApi.Validators.RequestModels.PostTags;
using FluentValidation;

namespace ExtraApi.Validators.Validators.PostTags
{
    public class UpdatePostTagRequestModelValidator : AbstractValidator<UpdatePostTagRequestModel>
    {
        public UpdatePostTagRequestModelValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçersiz Id");

            RuleFor(x => x.PostId)
                .GreaterThan(0).WithMessage("Geçersiz PostId");

            RuleFor(x => x.TagId)
                .GreaterThan(0).WithMessage("Geçersiz TagId");
        }
    }
}
