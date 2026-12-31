namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetAll
{
    public class GetLK_SecretLevelHandler : IRequestHandler<GetLK_SecretLevelQuery, Result<GetAllLkSecretLevelResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLK_SecretLevelHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves a paginated list of secret levels matching the specified search criteria.
        /// </summary>
        /// <param name="request">The query containing search parameters and pagination details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the list of secret levels and pagination information.</returns>

        public async Task<Result<GetAllLkSecretLevelResponse>> Handle(GetLK_SecretLevelQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<LKSecretLevel>()
                .GetAllAsNoTracking(x => string.IsNullOrWhiteSpace(request.requestdto.Search)
                                                     || x.NameAr.Contains(request.requestdto.Search)
                                                     || x.NameEn.Contains(request.requestdto.Search),
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllSecretLevelDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    Color = x.Color,
                    Weight = x.Weight,
                    CreateOn = x.CreatedOn,
                })
                .ToListAsync(cancellationToken);


            if (!list.Any())
                return Result<GetAllLkSecretLevelResponse>.Success(
                 null,
                 _sharedLocalizer["RetrievedSuccessfully"]);


            var response = new GetAllLkSecretLevelResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllLkSecretLevelResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}


