using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Put
{
    public class EditSettingFilterColumnHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IMapper _mapper) :
        IRequestHandler<EditSettingFilterColumnCommand, Result<EditSettingFilterColumnResponse>>
    {
        /// <summary>
        /// Asynchronously updates an existing filter column's configuration, localization names, index, and visibility.
        /// </summary>
        /// <param name="request">The command containing the updated filter column properties.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the filter column was updated successfully.</returns>
        public async Task<Result<EditSettingFilterColumnResponse>> Handle(EditSettingFilterColumnCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new EditSettingFilterColumnValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var entityToUpdate = _unitOfWork.Repository<SettingFilterColumn>()
                .GetAllAsTracking(x => x.Id == request.Id && x.State != State.Deleted)
                .FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<EditSettingFilterColumnResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entityToUpdate.IsSeed)
            {
                return Result<EditSettingFilterColumnResponse>.Error(
                _sharedLocalizer["CanNotUpEditAsItAddByAdmin"]);
            }

            entityToUpdate.NameEn = request.dto.NameEn;
            entityToUpdate.NameAr = request.dto.NameAr;
            entityToUpdate.Index = request.dto.Index;
            entityToUpdate.IsVisible = request.dto.IsVisible;

            await _unitOfWork.Repository<SettingFilterColumn>().UpdateAsync(entityToUpdate);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<EditSettingFilterColumnResponse>.Success(
                    new EditSettingFilterColumnResponse(),
                    _sharedLocalizer["UpdateSuccessfully"]);
        }
    }
}
