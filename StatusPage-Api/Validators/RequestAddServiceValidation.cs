using FluentValidation;
using statuspage.Dto;
namespace statuspage.Validators;
public class rqServiceValidation : AbstractValidator<rqService>
{
    public rqServiceValidation()
    {
        RuleFor(p => p.Name).NotEmpty().WithMessage("Name should not be empty!");
    }
}