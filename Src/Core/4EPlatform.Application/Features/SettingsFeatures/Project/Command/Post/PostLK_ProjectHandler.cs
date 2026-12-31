using _4EPlatform.Application.Features.SettingsFeatures.Project.Validations;

namespace _4EPlatform.Application.Features.SettingsFeatures.Project.Command.Post
{
    public class PostLK_ProjectHandler : IRequestHandler<PostLK_ProjectCommand, Result<PostLK_ProjectResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public PostLK_ProjectHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }
        /// <summary>
        /// Processes the PostLK_ProjectCommand to create a new project and returns the result.
        /// </summary>
        /// <param name="request">The command containing project data to be processed.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the ID of the newly created project and a success message.</returns>
        public async Task<Result<PostLK_ProjectResponse>> Handle(PostLK_ProjectCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PostLK_ProjectValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = _mapper.Map<LKProject>(request.Dto);


            await _unitOfWork.Repository<LKProject>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PostLK_ProjectResponse>.Success(
                   new PostLK_ProjectResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }


}

