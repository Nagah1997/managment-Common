using _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Put;

namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Validations
{
    public class PuLK_ProjectValidation : AbstractValidator<PutLK_ProjectCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public PuLK_ProjectValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;



            RuleFor(m => m.dto.TitleAr).NotEmpty().WithMessage(_stringLocalizer["TitleArMustNotEmpty"] ?? "Error Localizer")
                            .NotNull().WithMessage(_stringLocalizer["TitleArArabicNotNULL"] ?? "Error Localizer")
                            .Matches(@"^[\u0600-\u06FF\s0-9._]+$").WithMessage(_stringLocalizer["TitleArInArabicMustBeWrittenInArabicAAndCanContainNumbers"] ?? "Error Localizer");




            RuleFor(m => m.dto.DesciptionAr)
                .Matches(@"^[\u0600-\u06FF\s0-9._]+$")
                .WithMessage(_stringLocalizer["DesciptionArInArabicMustBeWrittenInArabicAAndCanContainNumbers"] ?? "Error Localizer")
                .When(x => !string.IsNullOrWhiteSpace(x.dto.DesciptionAr));
            RuleFor(m => m.dto.TitleEn).NotEmpty().WithMessage(_stringLocalizer["TitleEnMustNotEmpty"] ?? "Error Localizer")
                      .NotNull().WithMessage(_stringLocalizer["TitleEnMustNotNULL"] ?? "Error Localizer")
                      .Matches(@"^[A-Za-z\s0-9._]+$").WithMessage(_stringLocalizer["TitleEnInEnglishMustBeWrittenInEnglishAndCanContainNumbers"] ?? "Error Localizer");




            RuleFor(m => m.dto.DesciptionEn)
                        .Matches(@"^[A-Za-z\s0-9._]+$").WithMessage(_stringLocalizer["DesciptionEnInEnglishMustBeWrittenInEnglishAndCanContainNumbers"] ?? "Error Localizer")
                       .When(x => !string.IsNullOrWhiteSpace(x.dto.DesciptionEn));

            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheCombinationOfNameArAndNameEnMustBeUnique"] ?? "Error Localizer");
        }

        private bool IsUniqueNameCombination(PutLK_ProjectCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<LKProject>();

            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingLKStudyType = repository.GetAllAsTracking(x =>
        (x.TitleAr == command.dto.TitleAr || x.TitleEn == command.dto.TitleEn) && x.Id != command.Id).FirstOrDefault();

            return existingLKStudyType == null;
        }


    }


}

