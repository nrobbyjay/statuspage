using FluentValidation;
using statuspage.Dto;
namespace statuspage.Validators;
public class rqEventValidation: AbstractValidator<rqEvent>
{
    public rqEventValidation()
    {
        RuleFor(p => p.Id).NotEmpty().WithMessage("A valid service is required!");
        RuleFor(p => p.State >= 0 && p.State <=4).NotEmpty().WithMessage("State should have a valid value!");
    }
}