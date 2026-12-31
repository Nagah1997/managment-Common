using _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Put;

namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Validation
{
    internal class PutOpeningKeyValidation : AbstractValidator<PutOpeningKeyCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public PutOpeningKeyValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;






            RuleFor(m => m.dto.Name).NotEmpty().WithMessage(_stringLocalizer["NameMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameNotNULL"] ?? "Error Localizer");


            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheNameMustBeUnique"] ?? "Error Localizer");
        }
        private bool IsUniqueNameCombination(PutOpeningKeyCommand command)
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
            var existingOpeningKey = repository.GetAllAsTracking(x => x.Name == command.dto.Name && x.Id != command.Id).FirstOrDefault();

            return existingOpeningKey == null;
        }



    }
}
