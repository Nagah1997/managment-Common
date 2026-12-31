using _4EPlatForm.Infrastrucure.Repostories.JudgmentReports;
using _4EPlatForm.Infrastrucure.StoredTables;
using System.Text.Json;

namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.GetBlogsArchiveList
{
    public class GetBlogsArchiveListHandler(IJudgmentReportsRepository _judgmentReportsRepository)
        : IRequestHandler<GetBlogsArchiveListQuery, Result<GetBlogsArchiveListResponse>>
    {

        /// <summary>
        /// Retrieves a paginated list of blog archive items based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query containing parameters for filtering and pagination.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result with the paginated list of blog
        /// archive items.</returns>

        public async Task<Result<GetBlogsArchiveListResponse>> Handle(GetBlogsArchiveListQuery request, CancellationToken cancellationToken)
        {
            var req = request.Request;
            var pageNumber = req.PageNumber < 1 ? 1 : req.PageNumber;
            var pageSize = req.PageSize < 1 ? 10 : req.PageSize;

            var blogIds = req.BlogIds != null && req.BlogIds.Any()
                ? string.Join(",", req.BlogIds)
                : null;

            var (blogs, totalCount) = await _judgmentReportsRepository.GetBlogsArchiveListAsync(
                req.Search,
                (int?)req.BlogType,
                (int?)req.StageType,
                req.TeamMemberId,
                blogIds,
                pageNumber,
                pageSize,
                cancellationToken);

            var response = new GetBlogsArchiveListResponse
            {
                Blogs = blogs.Select(sql => new BlogArchiveItemDto
                {
                    Id = sql.Id,
                    Title = sql.Title,
                    BlogType = sql.BlogType,
                    JudgmentCount = sql.JudgmentCount,
                    PublishType = sql.PublishType,
                    PublishDate = sql.PublishDate,
                    PeriodStartDate = sql.PeriodStartDate,
                    PeriodEndDate = sql.PeriodEndDate,
                    StageTeams = !string.IsNullOrEmpty(sql.StageTeamsJson)
                        ? JsonSerializer.Deserialize<List<JudgmentReportStageTeamDto>>(sql.StageTeamsJson) ?? new()
                        : new()
                }).ToList(),
                PageIndex = pageNumber,
                PageSize = pageSize,
                TotalItems = totalCount,
                TotalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return Result<GetBlogsArchiveListResponse>.Success(response);
        }
    }
}
