
using _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Put;

namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Validation
{
    internal class PutLkUpdateDocumentRequestValidation : AbstractValidator<PutLkUpdateDocumentRequestCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public PutLkUpdateDocumentRequestValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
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
        private bool IsUniqueNameCombination(PutLkUpdateDocumentRequestCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<LkUpdateDocumentRequest>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingLkUpdateDocumentRequest = repository.GetAllAsTracking(x =>
        (x.NameAr == command.dto.NameAr || x.NameEn == command.dto.NameEn) && x.Id != command.Id).FirstOrDefault();

            return existingLkUpdateDocumentRequest == null;
        }


    }

}

