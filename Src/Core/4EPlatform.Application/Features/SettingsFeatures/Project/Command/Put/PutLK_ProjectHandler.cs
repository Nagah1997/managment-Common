using _4EPlatform.Application.Features.SettingsFeatures.Project.Validations;

namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Put
{
    public class PutLK_ProjectHandler : IRequestHandler<PutLK_ProjectCommand, Result<PutLk_ProjectResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;


        public PutLK_ProjectHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Handles updating a project based on the provided command.
        /// </summary>
        /// <param name="request">The command containing the project data to update.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the update operation was successful or failed.</returns>

        public async Task<Result<PutLk_ProjectResponse>> Handle(PutLK_ProjectCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PuLK_ProjectValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityToUpdate = _unitOfWork.Repository<LKProject>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted).FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<PutLk_ProjectResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entityToUpdate.IsSeed)
            {
                return Result<PutLk_ProjectResponse>.Error(
                _sharedLocalizer["CanNotUpEditAsItAddByAdmin"]);
            }

            var entityMapp = _mapper.Map(request.dto, entityToUpdate);

            await _unitOfWork.Repository<LKProject>().UpdateAsync(entityMapp);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PutLk_ProjectResponse>.Success(
                    new PutLk_ProjectResponse(),
                    _sharedLocalizer["UpdateSuccessfully"]);
        }

    }

}

