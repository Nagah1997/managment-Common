namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetAll
{
    public class GetLKIdentityTypeHandler :
        IRequestHandler<GetLKIdentityTypeQuery, Result<GetAllLkIdentityTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetLKIdentityTypeHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Handles retrieving a paginated list of LKIdentityType records with optional search filtering.
        /// 
        /// Steps:
        /// 1. Fetches LKIdentityType records using pagination parameters (PageNumber, PageSize).
        /// 2. Applies optional search filter on NameAr or NameEn if SearchTerm is provided.
        /// 3. Retrieves the LastUpdated date from the max UpdatedOn across all filtered records.
        /// 4. Maps each entity to GetAllLKIdentityTypeDto using projection.
        /// 5. Returns NotFound if no records are found.
        /// 6. Prepares the response including pagination metadata and LastUpdated.
        /// 7. Returns a successful result with the retrieved list and pagination details.
        /// </summary>
        /// <param name="request">Contains pagination parameters (PageNumber, PageSize) and optional SearchTerm.</param>
        /// <param name="cancellationToken">Token to cancel the async operation if needed.</param>
        /// <returns>A paginated result containing the list of LKIdentityTypes and the LastUpdated date.</returns>
        public async Task<Result<GetAllLkIdentityTypeResponse>> Handle(
            GetLKIdentityTypeQuery request,
            CancellationToken cancellationToken)
        {
            var query = _unitOfWork
                .Repository<Domain.Models.LookUp.LKIdentityType>()
                .GetAllAsNoTracking(request.requestdto.PageNumber,
                                     request.requestdto.PageSize,
                                     ref _ResponsePagination);
            if (!string.IsNullOrEmpty(request.requestdto.SearchTerm))
            {
                query = query.Where(x =>
                x.NameAr.Contains(request.requestdto.SearchTerm) ||
                x.NameEn.Contains(request.requestdto.SearchTerm));
            }
            var lastupdated = await query.MaxAsync(x => x.UpdatedOn, cancellationToken);

            var list = await query
                .Select(x => new GetAllLKIdentityTypeDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    IsSeed = x.IsSeed,
                    CreatedOn = x.CreatedOn,
                    UpdatedOn = x.UpdatedOn
                })
                .ToListAsync(cancellationToken);


            var response = new GetAllLkIdentityTypeResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                LastUpdated = lastupdated,
                dto = list
            };

            return Result<GetAllLkIdentityTypeResponse>.Success(
                response,
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}