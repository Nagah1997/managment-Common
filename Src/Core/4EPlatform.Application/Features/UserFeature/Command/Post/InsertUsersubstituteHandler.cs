using _4EPlatform.Application.Features.UserFeature.Validations;
using _4EPlatform.Domain.Models.User;

namespace _4EPlatform.Application.Features.UserFeature.Command.Post
{
    public class InsertUsersubstituteHandler : IRequestHandler<InsertUsersubstituteCommand, Result<InsertUsersubstituteResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public InsertUsersubstituteHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }
        /// <summary>
        /// Handles inserting a new Usersubstitute entity:
        /// /// Checks if the combination of MainUserId and SubstituteUserId is unique:
        /// 1. Retrieves the Usersubstitute repository from UnitOfWork.
        /// 2. Searches for an existing entity with the same MainUserId and SubstituteUserId.
        /// 3. Returns true if no matching record exists (valid case).
        /// 4. Returns false if a duplicate is found (invalid case).
        /// 1. Validates the incoming request using InsertUsersubstituteValidation.
        /// 2. Returns validation errors if the request is invalid.
        /// 3. Maps the DTO to a Usersubstitute entity.
        /// 4. Adds the entity to the repository asynchronously.
        /// 5. Saves changes and commits the transaction.
        /// 6. Returns a success result with the created entity Id and a localized success message.
        /// </summary>
        public async Task<Result<InsertUsersubstituteResponse>> Handle(InsertUsersubstituteCommand request, CancellationToken cancellationToken)
        {
            var validator = new InsertUsersubstituteValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);

            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var entityMapping = _mapper.Map<Usersubstitute>(request.Dto);

            await _unitOfWork.Repository<Usersubstitute>().AddAsync(entityMapping);

            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();

            return Result<InsertUsersubstituteResponse>.Success(
                   new InsertUsersubstituteResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }


    }

}
