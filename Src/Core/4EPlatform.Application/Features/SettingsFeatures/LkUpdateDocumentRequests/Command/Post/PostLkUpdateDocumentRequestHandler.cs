using _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Post
{
    public class PostLkUpdateDocumentRequestHandler : IRequestHandler<PostLkUpdateDocumentRequestCommand, Result<PostLkUpdateDocumentRequestResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public PostLkUpdateDocumentRequestHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Asynchronously creates a new document update request after validating the command.
        /// </summary>
        /// <param name="request">The command containing document update request details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the ID of the created document update request.</returns>
        public async Task<Result<PostLkUpdateDocumentRequestResponse>> Handle(PostLkUpdateDocumentRequestCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PostLkUpdateDocumentRequestValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = _mapper.Map<LkUpdateDocumentRequest>(request.Dto);


            await _unitOfWork.Repository<LkUpdateDocumentRequest>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PostLkUpdateDocumentRequestResponse>.Success(
                   new PostLkUpdateDocumentRequestResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }

}


