namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Query.GetById
{
    public class GetLKAttachmentByIdHandler : IRequestHandler<GetLKAttachmentByIdQuery, Result<GetLKAttachmentTypeByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetLKAttachmentByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Asynchronously retrieves an attachment type by its identifier.
        /// </summary>
        /// <param name="request">The query containing the identifier of the attachment type to retrieve.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the response with the attachment type data.</returns>
        public async Task<Result<GetLKAttachmentTypeByIdResponse>> Handle(GetLKAttachmentByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<LkAttachmentType>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                           .Select(pt => new LKAttachmentDto()
                           {
                               Id = pt.Id,
                               NameAr = pt.NameAr,
                               NameEn = pt.NameEn,

                           }).FirstOrDefaultAsync() ?? new LKAttachmentDto();



            return Result<GetLKAttachmentTypeByIdResponse>
                .Success(new GetLKAttachmentTypeByIdResponse() { Dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }

}

