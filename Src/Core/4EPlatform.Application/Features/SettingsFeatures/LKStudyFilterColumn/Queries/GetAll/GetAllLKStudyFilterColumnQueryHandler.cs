namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Queries.GetAll
{
    public class GetAllLKStudyFilterColumnQueryHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<GetAllLKStudyFilterColumnQuery, Result<GetAllLKStudyFilterColumnResponse>>
    {

        /// <summary>
        /// Retrieves all lookup study filter columns that are not deleted.
        /// </summary>
        /// <param name="request">The query containing parameters for retrieving the lookup study filter columns.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the response with the list of lookup study filter columns.</returns>

        public async Task<Result<GetAllLKStudyFilterColumnResponse>> Handle(GetAllLKStudyFilterColumnQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<Domain.Models.LookUp.LKStudyFilterColumn>()
                .GetAllAsNoTracking(x => x.State == State.NotDeleted)
                .Select(x => new GetAllLKStudyFilterColumnDto()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn
                })
                .ToListAsync(cancellationToken);

            var response = new GetAllLKStudyFilterColumnResponse
            {
                dto = list
            };

            return Result<GetAllLKStudyFilterColumnResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
