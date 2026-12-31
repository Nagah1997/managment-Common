

using _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyDirections.Command.Post
{
    public class PostLK_StudyDirectionHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer,
        IMapper _mapper)
        : IRequestHandler<PostLK_StudyDirectionCommand, Result<PostLK_StudyDirectionResponse>>
    {
        /// <summary>
        /// Processes the PostLK_StudyDirectionCommand to validate, map, and persist a new study direction.
        /// </summary>
        /// <param name="request">The command containing the data transfer object for the study direction.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the operation to complete.</param>
        /// <returns>A result containing the response with the ID of the added study direction or an error list if validation
        /// fails.</returns>
        public async Task<Result<PostLK_StudyDirectionResponse>> Handle(PostLK_StudyDirectionCommand request, CancellationToken cancellationToken)
        {
            var validator = new PostLK_StudyDirectionValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);

            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var entityMapping = _mapper.Map<LKStudyDirection>(request.Dto);

            await _unitOfWork.Repository<LKStudyDirection>().AddAsync(entityMapping);

            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            return Result<PostLK_StudyDirectionResponse>.Success(
                   new PostLK_StudyDirectionResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }

}

