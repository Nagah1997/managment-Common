

using _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Post;

namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Validation
{
    public class PostLkUpdateDocumentRequestValidation : AbstractValidator<PostLkUpdateDocumentRequestCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Validates the data of a new update document request, including Arabic and English name validation and name uniqueness.
        /// </summary>
        public PostLkUpdateDocumentRequestValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.Dto.NameAr).NotEmpty().WithMessage(_stringLocalizer["NameArMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameArabicNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[\u0600-\u06FF\s0-9._]+$").WithMessage(_stringLocalizer["NameInArabicMustBeWrittenInArabicAAndCanContainNumbers"] ?? "Error Localizer");




            RuleFor(m => m.Dto.NameEn).NotEmpty().WithMessage(_stringLocalizer["NameEnglishMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameEnglishNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[A-Za-z\s0-9._]+$").WithMessage(_stringLocalizer["NameInEnglishMustBeWrittenInEnglishAndCanContainNumbers"] ?? "Error Localizer");

            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheCombinationOfNameArAndNameEnMustBeUnique"] ?? "Error Localizer");
        }
        private bool IsUniqueNameCombination(PostLkUpdateDocumentRequestCommand command)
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
     (x.NameAr == command.Dto.NameAr || x.NameEn == command.Dto.NameEn)).FirstOrDefault();

            return existingLkUpdateDocumentRequest == null;
        }



    }
}
