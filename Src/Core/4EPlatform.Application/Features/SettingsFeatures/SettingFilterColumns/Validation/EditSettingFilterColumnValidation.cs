using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Put;

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Validation
{
    public class EditSettingFilterColumnValidation : AbstractValidator<EditSettingFilterColumnCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the EditSettingFilterColumnValidation class with rules for validating Arabic
        /// and English names and ensuring their uniqueness.
        /// </summary>
        /// <param name="unitOfWork">The unit of work used for database operations.</param>
        /// <param name="stringLocalizer">The string localizer for retrieving localized validation messages.</param>

        public EditSettingFilterColumnValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.dto.NameAr).NotEmpty().WithMessage(_stringLocalizer["NameArMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameArabicNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[\u0600-\u06FF\s0-9._]+$").WithMessage(_stringLocalizer["NameInArabicMustBeWrittenInArabicAAndCanContainNumbers"] ?? "Error Localizer");




            RuleFor(m => m.dto.NameEn).NotEmpty().WithMessage(_stringLocalizer["NameEnglishMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameEnglishNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[A-Za-z\s0-9._]+$").WithMessage(_stringLocalizer["NameInEnglishMustBeWrittenInEnglishAndCanContainNumbers"] ?? "Error Localizer");

            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheCombinationOfNameArAndNameEnMustBeUnique"] ?? "Error Localizer");
        }
        private bool IsUniqueNameCombination(EditSettingFilterColumnCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<SettingFilterColumn>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingTemplateDraftType = repository.GetAllAsTracking(x =>
        (x.NameAr == command.dto.NameAr || x.NameEn == command.dto.NameEn) && x.Id != command.Id).FirstOrDefault();

            return existingTemplateDraftType == null;
        }


    }

}




