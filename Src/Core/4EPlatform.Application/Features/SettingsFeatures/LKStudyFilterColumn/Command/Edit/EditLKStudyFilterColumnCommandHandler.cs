namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Edit
{
    public class EditLKStudyFilterColumnCommandHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
    IMapper _mapper)
        : IRequestHandler<EditLKStudyFilterColumnCommand, Result<EditLKStudyFilterColumnResponse>>
    {

        /// <summary>
        /// Handles the edit operation for a study filter column, including validation, update, and persistence.
        /// </summary>
        /// <param name="request">The command containing the details for editing the study filter column.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result indicating the success or failure of the edit operation, along with any relevant response data.</returns>
        public async Task<Result<EditLKStudyFilterColumnResponse>> Handle(EditLKStudyFilterColumnCommand request, CancellationToken cancellationToken)
        {
            var validator = new EditLKStudyFilterColumnValidation(_sharedLocalizer, _unitOfWork);
            var validationResult = validator.Validate(request);

            if (!validationResult.IsValid)
            {
                return Result<EditLKStudyFilterColumnResponse>.Error(
                    new ErrorList(validationResult.Errors
                        .Select(e => e.ErrorMessage)
                        .ToList()));
            }

            var entityToUpdate = _unitOfWork
                .Repository<Domain.Models.LookUp.LKStudyFilterColumn>()
                .GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                .FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<EditLKStudyFilterColumnResponse>.Error(
                    _sharedLocalizer["NotFound"]);
            }

            var mappedEntity = _mapper.Map(request.Dto, entityToUpdate);

            await _unitOfWork
                .Repository<Domain.Models.LookUp.LKStudyFilterColumn>()
                .UpdateAsync(mappedEntity);

            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            return Result<EditLKStudyFilterColumnResponse>.Success(
                new EditLKStudyFilterColumnResponse(),
                _sharedLocalizer["UpdateSuccessfully"]);
        }
    }
}
