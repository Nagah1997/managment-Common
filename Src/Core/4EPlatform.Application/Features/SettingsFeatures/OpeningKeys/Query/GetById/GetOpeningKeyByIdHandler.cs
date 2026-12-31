namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Query.GetById
{
    public class GetOpeningKeyByIdHandler : IRequestHandler<GetOpeningKeyByIdQuery, Result<GetOpeningKeyByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetOpeningKeyByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Retrieves an opening key by its identifier, excluding deleted records.
        /// </summary>
        /// <param name="request">The query containing the opening key identifier.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The result containing the requested opening key details.</returns>

        public async Task<Result<GetOpeningKeyByIdResponse>> Handle(GetOpeningKeyByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<OpeningKey>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                           .Select(pt => new OpeningKeyDto()
                           {
                               Id = pt.Id,
                               Name = pt.Name,

                           }).FirstOrDefaultAsync() ?? new OpeningKeyDto();

            return Result<GetOpeningKeyByIdResponse>
                .Success(new GetOpeningKeyByIdResponse() { Dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }

}

