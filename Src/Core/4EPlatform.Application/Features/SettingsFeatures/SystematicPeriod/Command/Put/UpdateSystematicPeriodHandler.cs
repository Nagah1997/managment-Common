using _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Command.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Command.Put
{
    public class UpdateSystematicPeriodHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer) :
        IRequestHandler<UpdateSystematicPeriodCommand, Result<UpdateSystematicPeriodResponse>>
    {

        /// <summary>
        /// Updates a systematic period with the specified details and returns the result of the operation.
        /// </summary>
        /// <param name="request">The command containing the updated systematic period information.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response of the update operation, including the ID of the updated systematic period.</returns>

        public async Task<Result<UpdateSystematicPeriodResponse>> Handle(UpdateSystematicPeriodCommand request, CancellationToken cancellationToken)
        {
            #region validation
            var validator = new UpdateSystematicPeriodValidator(_sharedLocalizer, _unitOfWork);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            #endregion
            var regularPeriod = _unitOfWork.Repository<Domain.Models.SLA.RegularPeriod>().GetAllAsNoTracking(x => x.Id == request.Request.RegularPeriodId).FirstOrDefault();
            if (regularPeriod == null)
            {
                return Result<UpdateSystematicPeriodResponse>.Error(_sharedLocalizer["RegularPeriodNotFound"]);
            }
            var entity = _unitOfWork.Repository<Domain.Models.SLA.SystematicPeriod>().GetAllAsNoTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<UpdateSystematicPeriodResponse>.Error(_sharedLocalizer["NotFound"]);
            }

            entity.NameAr = request.Request.NameAr;
            entity.NameEn = request.Request.NameEn;
            entity.Percentage = request.Request.Percentage;
            entity.RegularPeriodId = request.Request.RegularPeriodId;
            entity.SystematicType = request.Request.SystematicType;

            await _unitOfWork.Repository<Domain.Models.SLA.SystematicPeriod>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<UpdateSystematicPeriodResponse>.Success(new UpdateSystematicPeriodResponse() { Id = entity.Id }, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
