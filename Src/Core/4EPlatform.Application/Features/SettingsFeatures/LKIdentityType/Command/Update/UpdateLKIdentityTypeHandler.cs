using _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Put
{
    public class UpdateLKIdentityTypeHandler : IRequestHandler<UpdateLKIdentityTypeCommand, Result<UpdateLKIdentityTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public UpdateLKIdentityTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Handles updating an existing LKIdentityType record by its unique identifier.
        /// Allows modifying the Arabic and English names.
        /// Returns NotFound if the record does not exist or has been deleted.
        /// </summary>
        /// <param name="request">The command containing the Id and updated NameAr and NameEn.</param>
        /// <param name="cancellationToken">Token to cancel the async operation if needed.</param>
        /// <returns>
        /// Returns <see cref="Result{UpdateLKIdentityTypeResponse}"/> on success,
        /// or an error message if validation failed or the record was not found.
        /// </returns>
        public async Task<Result<UpdateLKIdentityTypeResponse>> Handle(UpdateLKIdentityTypeCommand request, CancellationToken cancellationToken)
        {
            // Validate
            var validator = new UpdateLKIdentityTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var entityToUpdate = _unitOfWork.Repository<Domain.Models.LookUp.LKIdentityType>()
                .GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                .FirstOrDefault();

            if (entityToUpdate == null)
                return Result<UpdateLKIdentityTypeResponse>.Error(_sharedLocalizer["NotFound"]);

            entityToUpdate.NameAr = request.dto.NameAr; 
            entityToUpdate.NameEn = request.dto.NameEn;
            await _unitOfWork.Repository<Domain.Models.LookUp.LKIdentityType>().UpdateAsync(entityToUpdate);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            return Result<UpdateLKIdentityTypeResponse>.Success(
                new UpdateLKIdentityTypeResponse(),
                _sharedLocalizer["UpdateSuccessfully"]);
        }
    }
}