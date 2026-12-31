using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Post;

namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Validation
{
    public class InsertLK_AttachmentTypeValidation : AbstractValidator<InsertLKAttachmentType_Command>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public InsertLK_AttachmentTypeValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.Dto.NameAr).NotEmpty().WithMessage(_stringLocalizer["NameArMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameArabicNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[\u0600-\u06FF\s0-9._]+$").WithMessage(_stringLocalizer["NameInArabicMustBeWrittenInArabicAAndCanContainNumbers"] ?? "Error Localizer");




            RuleFor(m => m.Dto.NameEn)
                .Matches(@"^[A-Za-z\s0-9._]+$").WithMessage(_stringLocalizer["NameInEnglishMustBeWrittenInEnglishAndCanContainNumbers"] ?? "Error Localizer")
                .When(x => !string.IsNullOrWhiteSpace(x.Dto.NameEn));

            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheCombinationOfNameArAndNameEnMustBeUnique"] ?? "Error Localizer");
        }
        private bool IsUniqueNameCombination(InsertLKAttachmentType_Command command)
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
            var hasNameEn = !string.IsNullOrWhiteSpace(command.Dto.NameEn);
            var existingLkAttachmentType = repository.GetAllAsTracking(x =>
                x.NameAr == command.Dto.NameAr || (hasNameEn && x.NameEn == command.Dto.NameEn)).FirstOrDefault();

            return existingLkAttachmentType == null;
        }


    }
}
