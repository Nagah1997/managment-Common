using _4EPlatform.Application.Features.UserFeature.Command.Post;
using _4EPlatform.Domain.Models.User;

namespace _4EPlatform.Application.Features.UserFeature.Validations
{
    public class InsertUsersubstituteValidation : AbstractValidator<InsertUsersubstituteCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public InsertUsersubstituteValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.Dto.MainUserId).NotEmpty().WithMessage(_stringLocalizer["FieldRequired"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["FieldRequired"] ?? "Error Localizer");





            RuleFor(m => m.Dto.substituteUserId).NotEmpty().WithMessage(_stringLocalizer["FieldRequired"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["FieldRequired"] ?? "Error Localizer");

            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheCombinationOfMainUserIdAndSubstituteUserIdMustBeUnique"] ?? "Error Localizer");
        }
        private bool IsUniqueNameCombination(InsertUsersubstituteCommand command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<Usersubstitute>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingEntity = repository.GetAllAsTracking(x =>
     (x.MainUserId == command.Dto.MainUserId && x.substituteUserId == command.Dto.substituteUserId)).FirstOrDefault();

            return existingEntity == null;
        }



    }
}

