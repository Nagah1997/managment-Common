using _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Command.Put
{
    public class PutLKTransactionLevelHandler : IRequestHandler<PutLKTransactionLevelCommand, Result<PutLKTransactionLevelResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;


        public PutLKTransactionLevelHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }
        /// <summary>
        /// Updates a transaction level based on the provided command.
        /// </summary>
        /// <param name="request">The command containing the transaction level update details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the update was successful or an error occurred.</returns>
        public async Task<Result<PutLKTransactionLevelResponse>> Handle(PutLKTransactionLevelCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PutLKTransactionLevelValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityToUpdate = _unitOfWork.Repository<LKTransactionLevel>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted).FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<PutLKTransactionLevelResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            //if (entityToUpdate.IsSeed)
            //{
            //    return Result<PutLKTransactionLevelResponse>.Error(
            //    _sharedLocalizer["CanNotUpEditAsItAddByAdmin"]);
            //}

            var entityMapp = _mapper.Map(request.dto, entityToUpdate);

            await _unitOfWork.Repository<LKTransactionLevel>().UpdateAsync(entityMapp);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PutLKTransactionLevelResponse>.Success(
                    new PutLKTransactionLevelResponse(),
                    _sharedLocalizer["UpdateSuccessfully"]);
        }

    }

}

