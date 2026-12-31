namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Command.Insert
{
    internal class InsertLKStudyFilterColumnCommandHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer,
        IMapper _mapper)
        : IRequestHandler<InsertLKStudyFilterColumnCommand, Result<InsertLKStudyFilterColumnResponse>>
    {

        /// <summary>
        /// Handles the insertion of a new LKStudyFilterColumn entity.
        /// </summary>
        /// <param name="request">The command containing the data transfer object for the LKStudyFilterColumn to be inserted.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the response with the ID of the newly added LKStudyFilterColumn.</returns>

        public async Task<Result<InsertLKStudyFilterColumnResponse>> Handle(InsertLKStudyFilterColumnCommand request, CancellationToken cancellationToken)
        {
            var validator = new InsertLKStudyFilterColumnValidation(_sharedLocalizer, _unitOfWork);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = _mapper.Map<Domain.Models.LookUp.LKStudyFilterColumn>(request.Dto);

            entityMapping.IsSeed = false;

            await _unitOfWork.Repository<Domain.Models.LookUp.LKStudyFilterColumn>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<InsertLKStudyFilterColumnResponse>.Success(
                   new InsertLKStudyFilterColumnResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }
    }
}
