using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Post
{
    public class PostLKTransactionTypeHandler : IRequestHandler<PostLKTransactionTypeCommand, Result<PostLKTransactionTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public PostLKTransactionTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }
        /// <summary>
        /// Creates a new LKTransactionType entity based on the provided command and returns the result with the new
        /// entity's ID.
        /// </summary>
        /// <param name="request">The command containing data for the LKTransactionType to be created.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the ID of the newly created LKTransactionType.</returns>
        public async Task<Result<PostLKTransactionTypeResponse>> Handle(PostLKTransactionTypeCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PostLKTransactionTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = _mapper.Map<LKTransactionType>(request.Dto);


            await _unitOfWork.Repository<LKTransactionType>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PostLKTransactionTypeResponse>.Success(
                   new PostLKTransactionTypeResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }



    }
}
