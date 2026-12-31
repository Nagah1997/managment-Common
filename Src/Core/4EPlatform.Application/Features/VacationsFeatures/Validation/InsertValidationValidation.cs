using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Post;
using _4EPlatform.Application.Features.VacationsFeatures.Command.Post;
using _4EPlatform.Domain.Models.Vacations;

namespace _4EPlatform.Application.Features.VacationsFeatures.Validation
{
    public class InsertValidationValidation : AbstractValidator<InsertVacationsCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public InsertValidationValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.Dto.TitleName).NotEmpty().WithMessage(_stringLocalizer["TitleNameMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["TitleNameNotNULL"] ?? "Error Localizer");

            RuleFor(m => m.Dto.Description).NotEmpty().WithMessage(_stringLocalizer["DescriptionMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["DescriptionNotNULL"] ?? "Error Localizer");

            RuleFor(m => m.Dto.EndDate).NotEmpty().WithMessage(_stringLocalizer["EndDateMustNotEmpty"] ?? "Error Localizer")
                     .NotNull().WithMessage(_stringLocalizer["EndDateNotNULL"] ?? "Error Localizer");

            RuleFor(m => m.Dto.StartDate).NotEmpty().WithMessage(_stringLocalizer["StartDateeMustNotEmpty"] ?? "Error Localizer")
                .NotNull().WithMessage(_stringLocalizer["StartDateNULL"] ?? "Error Localizer");

            RuleFor(m => m.Dto.Description).NotEmpty().WithMessage(_stringLocalizer["DescriptionMustNotEmpty"] ?? "Error Localizer")
                     .NotNull().WithMessage(_stringLocalizer["DescriptionNotNULL"] ?? "Error Localizer");


            RuleFor(x => x)
               .Must(CheckEndDate)
               .WithMessage(_stringLocalizer["TheStarttimeOfTheVacationMustBeAfterTheEndOfTheLastVacation."] ?? "Error Localizer");
        }
        
      
        private bool CheckEndDate(InsertVacationsCommand command)
        {

            if (command?.Dto == null)
            {
                // invalid command/dto
                return false;
            }

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<UserVacation>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }

            var lastUserVacation = repository
              .GetAllAsNoTracking(a => a.UserId == command.Dto.UserId)
              .OrderBy(a => a.CreatedOn)
              .LastOrDefault();

            // No previous vacation -> valid
            if (lastUserVacation == null)
            {
                return true;
            }

            // If the last vacation has no end date (still open) -> invalid
            if (lastUserVacation.EndDate == default)
            {
                return false;
            }

            // Ensure the new vacation has a valid start date
            var newStart = command.Dto.StartDate;
            if (newStart == default)
            {
                return false;
            }

            // Valid only if the new vacation starts strictly after the last vacation's end
            return newStart > lastUserVacation.EndDate;
        }

    }
}
