using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Post;
using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Put;
using FluentValidation;

namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Validation
{
    internal class PostLK_SecretLevelValidation : AbstractValidator<PostLK_SecretLevelCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public PostLK_SecretLevelValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.Dto.NameAr).NotEmpty().WithMessage(_stringLocalizer["NameArMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameArabicNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[\u0600-\u06FF\s0-9._]+$").WithMessage(_stringLocalizer["NameInArabicMustBeWrittenInArabicAAndCanContainNumbers"] ?? "Error Localizer");


            RuleFor(x => x.Dto.Weight)
                .Must(x => x > 0)
                .WithMessage(_stringLocalizer["BiggerThanZero"]);

            RuleFor(m => m.Dto.NameEn).NotEmpty().WithMessage(_stringLocalizer["NameEnglishMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameEnglishNotNULL"] ?? "Error Localizer")
                        .Matches(@"^[A-Za-z\s0-9._]+$").WithMessage(_stringLocalizer["NameInEnglishMustBeWrittenInEnglishAndCanContainNumbers"] ?? "Error Localizer");

            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheCombinationOfNameArAndNameEnMustBeUnique"] ?? "Error Localizer");

            RuleFor(x => x)
             .Must(IsUniqueColor)
             .WithMessage(_stringLocalizer["UniqueColor"] ?? "Error localizer");
        }
        private bool IsUniqueNameCombination(PostLK_SecretLevelCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<LKSecretLevel>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingLKStudyType = repository.GetAllAsTracking(x =>
     (x.NameAr == command.Dto.NameAr || x.NameEn == command.Dto.NameEn)).FirstOrDefault();

            return existingLKStudyType == null;
        }
        private bool IsUniqueColor(PostLK_SecretLevelCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<
                LKSecretLevel>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingLKStudyType = repository.GetAllAsTracking(x =>
                (x.Color == command.Dto.Color) ).FirstOrDefault();

            return existingLKStudyType == null;
        }

    }

}
