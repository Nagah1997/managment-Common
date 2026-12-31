using _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Post;

namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Validation
{
    public class PostOpeningKeyValidation : AbstractValidator<PostOpeningKeyCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public PostOpeningKeyValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;






            RuleFor(m => m.Dto.Name).NotEmpty().WithMessage(_stringLocalizer["NameMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameNotNULL"] ?? "Error Localizer");


            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheNameMustBeUnique"] ?? "Error Localizer");
        }
        private bool IsUniqueNameCombination(PostOpeningKeyCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<OpeningKey>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingOpeningKey = repository.GetAllAsTracking(x =>
     (x.Name == command.Dto.Name)).FirstOrDefault();

            return existingOpeningKey == null;
        }



    }
}
