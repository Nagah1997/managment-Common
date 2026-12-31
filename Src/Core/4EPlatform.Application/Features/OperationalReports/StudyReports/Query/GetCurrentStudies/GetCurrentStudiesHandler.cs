using _4EPlatForm.Infrastrucure.Repostories.StudyReports;

namespace _4EPlatform.Application.Features.OperationalReports.StudyReports.Query.GetCurrentStudies
{
    public class GetCurrentStudiesHandler(
        IStudyReportsRepository _studyReportsRepository,
        IHttpContextAccessor _httpContextAccessor)
        : IRequestHandler<GetCurrentStudiesQuery, Result<GetCurrentStudiesResponse>>
    {
        /// <summary>
        /// Handles the retrieval of current studies based on the specified query parameters and returns a paginated
        /// response.
        /// </summary>
        /// <param name="request">The query containing parameters to filter and paginate the current studies.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the current studies and pagination details.</returns>

        public async Task<Result<GetCurrentStudiesResponse>> Handle(GetCurrentStudiesQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

            var req = request.Request;
            var pageNumber = req.PageNumber < 1 ? 1 : req.PageNumber;
            var pageSize = req.PageSize < 1 ? 10 : req.PageSize;

            var (studies, totalCount) = await _studyReportsRepository.GetCurrentStudiesAsync(
                currentUserId,
                req.StudyType,
                req.StudyStatus,
                req.TransactionTypeId,
                req.StudyWeight,
                req.FinalDateTo,
                req.StudyDirectionId,
                req.TransactionLevelId,
                req.SecretLevelId,
                req.Search,
                pageNumber,
                pageSize,
                cancellationToken);

            var response = new GetCurrentStudiesResponse
            {
                Studies = studies,
                PageIndex = pageNumber,
                PageSize = pageSize,
                TotalItems = totalCount,
                TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return Result<GetCurrentStudiesResponse>.Success(response);
        }
    }
}
