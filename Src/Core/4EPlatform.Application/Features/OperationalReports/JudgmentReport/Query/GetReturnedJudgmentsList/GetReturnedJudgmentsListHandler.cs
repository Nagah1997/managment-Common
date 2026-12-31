using _4EPlatForm.Infrastrucure.Repostories.JudgmentReports;

namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetReturnedJudgmentsList
{
    public class GetReturnedJudgmentsListHandler(IJudgmentReportsRepository _judgmentReportsRepository)
        : IRequestHandler<GetReturnedJudgmentsListQuery, Result<GetReturnedJudgmentsListResponse>>
    {
        /// <summary>
        /// Handles the asynchronous retrieval of a paginated list of returned judgments based on the specified query
        /// parameters.
        /// </summary>
        /// <param name="request">The query containing parameters for filtering and pagination.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result with the returned judgments list
        /// response.</returns>
        public async Task<Result<GetReturnedJudgmentsListResponse>> Handle(GetReturnedJudgmentsListQuery request, CancellationToken cancellationToken)
        {
            var req = request.Request;
            var pageNumber = req.PageNumber < 1 ? 1 : req.PageNumber;
            var pageSize = req.PageSize < 1 ? 10 : req.PageSize;

            var (judgments, totalCount) = await _judgmentReportsRepository.GetReturnedJudgmentsListAsync(
                req.Search,
                (int?)req.BlogType,
                (int?)req.CurrentStageType,
                (int?)req.ReturnedToStageType,
                pageNumber,
                pageSize,
                cancellationToken);

            var response = new GetReturnedJudgmentsListResponse
            {
                Judgments = judgments.Select(sql => new ReturnedJudgmentItemDto
                {
                    Id = sql.Id,
                    JudgmentId = sql.JudgmentId,
                    NumberOfJudgment = sql.NumberOfJudgment,
                    JudgmentType = (JudgmentBlogType?)sql.JudgmentType,
                    ReturnedFromStageType = (JudgmentStageType?)sql.ReturnedFromStageType,
                    ReturnedFromUserId = sql.ReturnedFromUserId,
                    ReturnedFromUserName = sql.ReturnedFromUserName,
                    ReturnedToStageType = (JudgmentStageType?)sql.ReturnedToStageType,
                    ReturnedToUserId = sql.ReturnedToUserId,
                    ReturnedToUserName = sql.ReturnedToUserName,
                    ReturnNote = sql.ReturnNote,
                    ReturnedOn = sql.ReturnedOn
                }).ToList(),
                PageIndex = pageNumber,
                PageSize = pageSize,
                TotalItems = totalCount,
                TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return Result<GetReturnedJudgmentsListResponse>.Success(response);
        }
    }
}
