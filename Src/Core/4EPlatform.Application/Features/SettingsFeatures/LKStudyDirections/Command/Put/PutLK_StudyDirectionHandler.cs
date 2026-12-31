using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Put
{
    public class PutLK_StudyDirectionHandler : IRequestHandler<PutLK_StudyDirectionCommand, Result<PutLK_StudyDirectionResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;


        public PutLK_StudyDirectionHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }
        /// <summary>
        /// Updates a study direction based on the provided command.
        /// </summary>
        /// <param name="request">The command containing update details for the study direction.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating the outcome of the update operation, including a response object if successful.</returns>
        public async Task<Result<PutLK_StudyDirectionResponse>> Handle(PutLK_StudyDirectionCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PutLK_StudyDirectionValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityToUpdate = _unitOfWork.Repository<LKStudyDirection>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted).FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<PutLK_StudyDirectionResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            //if (entityToUpdate.IsSeed)
            //{
            //    return Result<PutLK_StudyDirectionResponse>.Error(
            //    _sharedLocalizer["CanNotUpEditAsItAddByAdmin"]);
            //}

            var entityMapp = _mapper.Map(request.dto, entityToUpdate);

            await _unitOfWork.Repository<LKStudyDirection>().UpdateAsync(entityMapp);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PutLK_StudyDirectionResponse>.Success(
                    new PutLK_StudyDirectionResponse(),
                    _sharedLocalizer["UpdateSuccessfully"]);
        }


    }
}
