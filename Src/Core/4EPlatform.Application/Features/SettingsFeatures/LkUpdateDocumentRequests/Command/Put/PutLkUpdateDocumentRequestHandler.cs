

using _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Command.Put
{
    public class PutLkUpdateDocumentRequestHandler : IRequestHandler<PutLkUpdateDocumentRequestCommand, Result<PutLkUpdateDocumentRequestResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;


        public PutLkUpdateDocumentRequestHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Updates a document request with the provided details after validation.
        /// </summary>
        /// <param name="request">The command containing the updated document request information.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the update was successful, including any relevant messages.</returns>

        public async Task<Result<PutLkUpdateDocumentRequestResponse>> Handle(PutLkUpdateDocumentRequestCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PutLkUpdateDocumentRequestValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityToUpdate = _unitOfWork.Repository<LkUpdateDocumentRequest>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted).FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<PutLkUpdateDocumentRequestResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entityToUpdate.FromSeed)
            {
                return Result<PutLkUpdateDocumentRequestResponse>.Error(
                _sharedLocalizer["CanNotUpEditAsItAddByAdmin"]);
            }

            var entityMapp = _mapper.Map(request.dto, entityToUpdate);

            await _unitOfWork.Repository<LkUpdateDocumentRequest>().UpdateAsync(entityMapp);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PutLkUpdateDocumentRequestResponse>.Success(
                    new PutLkUpdateDocumentRequestResponse(),
                    _sharedLocalizer["UpdateSuccessfully"]);
        }

    }
}


