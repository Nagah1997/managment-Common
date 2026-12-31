using _4EPlatform.Application.Features.VacationsFeatures.Command.EditVacation;

namespace _4EPlatform.Application.Features.VacationsFeatures.Validation
{
    public class EditVacationValidation : AbstractValidator<EditVacationRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;
        public EditVacationValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.VacationId).NotEmpty().WithMessage(_stringLocalizer["VacationIdMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["VacationIdNotNULL"] ?? "Error Localizer");

            RuleFor(m => m.NewStartDate).LessThan(m => m.NewEndDate).WithMessage(_stringLocalizer["NewStartDateMustBeLessThanNewEndDate"] ?? "Error Localizer");
        }

    }
}
