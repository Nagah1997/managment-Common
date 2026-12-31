

using _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Command.Post
{
    public class PostLLK_SecretLevelHandler : IRequestHandler<PostLK_SecretLevelCommand, Result<PostLK_SecretLevelResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public PostLLK_SecretLevelHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Creates a new secret level using the provided command and returns the result with the new secret level's ID.
        /// </summary>
        /// <param name="request">The command containing the data transfer object for the secret level to create.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the ID of the newly created secret level.</returns>

        public async Task<Result<PostLK_SecretLevelResponse>> Handle(PostLK_SecretLevelCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PostLK_SecretLevelValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = _mapper.Map<LKSecretLevel>(request.Dto);


            await _unitOfWork.Repository<LKSecretLevel>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PostLK_SecretLevelResponse>.Success(
                   new PostLK_SecretLevelResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }

}
