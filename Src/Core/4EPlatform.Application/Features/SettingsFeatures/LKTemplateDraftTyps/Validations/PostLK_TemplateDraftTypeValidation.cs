using _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Command.Post;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Validations
{
    public class PostLK_TemplateDraftTypeValidation : AbstractValidator<InsertLKTemplateDraftType_Command>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public PostLK_TemplateDraftTypeValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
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
        private bool IsUniqueNameCombination(InsertLKTemplateDraftType_Command command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<TemplateDraftType>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingTemplateDraftType = repository.GetAllAsTracking(x =>
     (x.NameAr == command.Dto.NameAr || x.NameEn == command.Dto.NameEn)).FirstOrDefault();

            return existingTemplateDraftType == null;
        }

    }
}
