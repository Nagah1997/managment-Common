using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Put;

namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Validation
{
    public class EditLK_AttachmentTypeValidation : AbstractValidator<EditLK_AttachmentTypeCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the EditLK_AttachmentTypeValidation class, configuring validation rules for
        /// editing attachment types, including required fields, language-specific formats, and uniqueness constraints.
        /// </summary>
        /// <param name="unitOfWork">Unit of work used for database operations during validation.</param>
        /// <param name="stringLocalizer">Localizer for retrieving localized validation messages.</param>
        public EditLK_AttachmentTypeValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.dto.NameAr).NotEmpty().WithMessage(_stringLocalizer["NameArMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameArabicNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[\u0600-\u06FF\s0-9._]+$").WithMessage(_stringLocalizer["NameInArabicMustBeWrittenInArabicAAndCanContainNumbers"] ?? "Error Localizer");




            RuleFor(m => m.dto.NameEn)
                .Matches(@"^[A-Za-z\s0-9._]+$").WithMessage(_stringLocalizer["NameInEnglishMustBeWrittenInEnglishAndCanContainNumbers"] ?? "Error Localizer")
                .When(x => !string.IsNullOrWhiteSpace(x.dto.NameEn));

            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheCombinationOfNameArAndNameEnMustBeUnique"] ?? "Error Localizer");
        }
        private bool IsUniqueNameCombination(EditLK_AttachmentTypeCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<LkAttachmentType>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var hasNameEn = !string.IsNullOrWhiteSpace(command.dto.NameEn);
            var existingTemplateDraftType = repository.GetAllAsTracking(x =>
                (x.NameAr == command.dto.NameAr || (hasNameEn && x.NameEn == command.dto.NameEn)) && x.Id != command.Id).FirstOrDefault();

            return existingTemplateDraftType == null;
        }


    }

}




