using _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Validations;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Command.Post
{
    public class InsertLK_TemplateDraftTypeHandler : IRequestHandler<InsertLKTemplateDraftType_Command, Result<InsertLK_TemplateDraftTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public InsertLK_TemplateDraftTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Asynchronously inserts a new template draft type after validating the request.
        /// </summary>
        /// <param name="request">The command containing the template draft type data to insert.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the ID of the created template draft type.</returns>
        public async Task<Result<InsertLK_TemplateDraftTypeResponse>> Handle(InsertLKTemplateDraftType_Command request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PostLK_TemplateDraftTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = _mapper.Map<TemplateDraftType>(request.Dto);


            await _unitOfWork.Repository<TemplateDraftType>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<InsertLK_TemplateDraftTypeResponse>.Success(
                   new InsertLK_TemplateDraftTypeResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }

}


