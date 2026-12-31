using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Post
{
    public class PostLKTransactionLevelHandler : IRequestHandler<PostLKTransactionLevelCommand, Result<PostLKTransactionLevelResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public PostLKTransactionLevelHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }
        /// <summary>
        /// Processes a PostLKTransactionLevelCommand to create a new LKTransactionLevel and returns the operation
        /// result.
        /// </summary>
        /// <param name="request">The command containing data for the new LKTransactionLevel.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the ID of the created LKTransactionLevel or an error list if
        /// validation fails.</returns>
        public async Task<Result<PostLKTransactionLevelResponse>> Handle(PostLKTransactionLevelCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PostLKTransactionLevelValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = _mapper.Map<LKTransactionLevel>(request.Dto);


            await _unitOfWork.Repository<LKTransactionLevel>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PostLKTransactionLevelResponse>.Success(
                   new PostLKTransactionLevelResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }


    }
}
