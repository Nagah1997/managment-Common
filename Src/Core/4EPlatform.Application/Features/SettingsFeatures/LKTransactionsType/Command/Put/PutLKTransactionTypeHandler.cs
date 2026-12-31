using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsType.Command.Put
{
    public class PutLKTransactionTypeHandler : IRequestHandler<PutLKTransactionTypeCommand, Result<PutLKTransactionTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;


        public PutLKTransactionTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }
        /// <summary>
        /// Handles updating an LKTransactionType entity based on the provided command.
        /// </summary>
        /// <param name="request">The command containing update details for the LKTransactionType.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating the outcome of the update operation, including a response object.</returns>
        public async Task<Result<PutLKTransactionTypeResponse>> Handle(PutLKTransactionTypeCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PutLKTransactionTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityToUpdate = _unitOfWork.Repository<LKTransactionType>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted).FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<PutLKTransactionTypeResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            //if (entityToUpdate.IsSeed)
            //{
            //    return Result<PutLKTransactionTypeResponse>.Error(
            //    _sharedLocalizer["CanNotUpEditAsItAddByAdmin"]);
            //}

            var entityMapp = _mapper.Map(request.dto, entityToUpdate);

            await _unitOfWork.Repository<LKTransactionType>().UpdateAsync(entityMapp);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PutLKTransactionTypeResponse>.Success(
                    new PutLKTransactionTypeResponse(),
                    _sharedLocalizer["UpdateSuccessfully"]);
        }

    }


}

