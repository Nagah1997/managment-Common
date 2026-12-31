using _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Validation;
using _4EPlatform.Domain.Models.LookUp;
using MediatR;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Command.Create
{
    public class CreateLKIdentityTypeHandler :
        IRequestHandler<CreateLKIdentityTypeCommand, Result<CreateLKIdentityTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public CreateLKIdentityTypeHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Handles the creation of a new identity type based on the specified command.
        /// </summary>
        /// <param name="request">The command containing the details required to create a new identity type. Cannot be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns> The task result contains a Result object with the response data for the created identity type if successful;
        /// otherwise, contains error information.</returns>
        public async Task<Result<CreateLKIdentityTypeResponse>> Handle(
            CreateLKIdentityTypeCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateLKIdentityTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entity = new Domain.Models.LookUp.LKIdentityType
            {
                NameAr = request.Request.NameAr,
                NameEn = request.Request.NameEn,
                IsSeed = false
            };

            await _unitOfWork.Repository<Domain.Models.LookUp.LKIdentityType>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<CreateLKIdentityTypeResponse>.Success(
                new CreateLKIdentityTypeResponse
                {
                    Id = entity.Id
                },
                _sharedLocalizer["CreatedSuccessfully"]);
        }
    }
}