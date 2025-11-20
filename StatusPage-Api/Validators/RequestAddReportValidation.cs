using FluentValidation;
using statuspage.Dto;
namespace statuspage.Validators;

public class rqReportValidation : AbstractValidator<rqReport>
{
    public rqReportValidation()
    {
        RuleFor(report => report.ServiceId).NotEmpty().WithMessage("Must have a valid service id!");
        RuleFor(report => report.Description).NotEmpty().WithMessage("Description must not be empty!");
    }
}