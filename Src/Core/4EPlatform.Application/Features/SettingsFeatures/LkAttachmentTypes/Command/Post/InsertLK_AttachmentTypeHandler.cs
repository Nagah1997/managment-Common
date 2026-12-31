using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Post
{
    public class InsertLK_AttachmentTypeHandler : IRequestHandler<InsertLKAttachmentType_Command, Result<InsertLK_AttachmentTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public InsertLK_AttachmentTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Inserts a new attachment type and returns the result with the ID of the newly created entity.
        /// </summary>
        /// <param name="request">The command containing the data transfer object for the attachment type to insert.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the ID of the added attachment type.</returns>

        public async Task<Result<InsertLK_AttachmentTypeResponse>> Handle(InsertLKAttachmentType_Command request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new InsertLK_AttachmentTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = _mapper.Map<LkAttachmentType>(request.Dto);


            await _unitOfWork.Repository<LkAttachmentType>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<InsertLK_AttachmentTypeResponse>.Success(
                   new InsertLK_AttachmentTypeResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }


}

