

using _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Command.Post
{
    internal class PostOpeningKeyHandler : IRequestHandler<PostOpeningKeyCommand, Result<PostOpeningKeyResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public PostOpeningKeyHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Processes the PostOpeningKeyCommand to validate input, add a new OpeningKey entity, and return the result
        /// with the new entity's ID.
        /// </summary>
        /// <param name="request">The command containing the data transfer object for the OpeningKey to add.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the ID of the newly created OpeningKey.</returns>

        public async Task<Result<PostOpeningKeyResponse>> Handle(PostOpeningKeyCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PostOpeningKeyValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = _mapper.Map<OpeningKey>(request.Dto);


            await _unitOfWork.Repository<OpeningKey>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PostOpeningKeyResponse>.Success(
                   new PostOpeningKeyResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }

}

