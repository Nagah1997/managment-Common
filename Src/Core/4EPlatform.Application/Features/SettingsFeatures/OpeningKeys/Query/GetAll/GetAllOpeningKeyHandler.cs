namespace _4EPlatform.Application.Features.SettingsFeatures.OpeningKeys.Query.GetAll
{
    public class GetAllOpeningKeyHandler : IRequestHandler<GetAllOpeningKeyQuery, Result<GetAllOpeningKeyResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetAllOpeningKeyHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves a paginated list of opening keys based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query containing pagination and filtering information.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the list of opening keys and pagination details.</returns>

        public async Task<Result<GetAllOpeningKeyResponse>> Handle(GetAllOpeningKeyQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<OpeningKey>()
                .GetAllAsNoTracking(
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllOpeningKeyDto()
                {
                    Id = x.Id,
                    Name = x.Name,
                    CreateOn = x.CreatedOn


                })
                .ToListAsync(cancellationToken);



            var response = new GetAllOpeningKeyResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                Dto = list

            };

            return Result<GetAllOpeningKeyResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }
}
