using _4EPlatform.Application.Features.VacationsFeatures.Command.DeleteVacation;

namespace _4EPlatform.Application.Features.VacationsFeatures.Validation
{
    public class DeleteVacationValidation : AbstractValidator<DeleteVacationRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteVacationValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.VacationId).NotEmpty().WithMessage(_stringLocalizer["VacationIdMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["VacationIdNotNULL"] ?? "Error Localizer");

        }

    }
}
