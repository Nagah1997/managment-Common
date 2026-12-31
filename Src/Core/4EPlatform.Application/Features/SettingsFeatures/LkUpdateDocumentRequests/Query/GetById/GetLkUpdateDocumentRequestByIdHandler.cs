namespace _4EPlatform.Application.Features.SettingsFeatures.LkUpdateDocumentRequests.Query.GetById
{
    public class GetLkUpdateDocumentRequestByIdHandler : IRequestHandler<GetLkUpdateDocumentRequestByIdQuery, Result<GetLkUpdateDocumentRequestByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetLkUpdateDocumentRequestByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Retrieves a document request by its identifier.
        /// </summary>
        /// <param name="request">The query containing the identifier of the document request to retrieve.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the response with the document request data.</returns>
        public async Task<Result<GetLkUpdateDocumentRequestByIdResponse>> Handle(GetLkUpdateDocumentRequestByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<LkUpdateDocumentRequest>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                           .Select(pt => new LkUpdateDocumentRequestDto()
                           {
                               Id = pt.Id,
                               NameAr = pt.NameAr,
                               NameEn = pt.NameEn,

                           }).FirstOrDefaultAsync() ?? new LkUpdateDocumentRequestDto();



            return Result<GetLkUpdateDocumentRequestByIdResponse>
                .Success(new GetLkUpdateDocumentRequestByIdResponse() { Dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }
}
