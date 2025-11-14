using FluentValidation;

namespace SeasiaConnectSalary.Application.Features.UserFeatures.CheckLoginData
{
    public sealed class CheckLoginDataValidator : AbstractValidator<CheckLoginDataRequest>
    {
        public CheckLoginDataValidator()
        {
            RuleFor(v => v.Email)
               .MaximumLength(100).WithMessage("Valid Email")
                .NotEmpty().WithMessage("Empty").EmailAddress().WithMessage("System cannot find the combination of this Username and Password. Please try again.");

            RuleFor(v => v.Password)
                .NotEmpty().WithMessage("Empty");
        }
    }
}
