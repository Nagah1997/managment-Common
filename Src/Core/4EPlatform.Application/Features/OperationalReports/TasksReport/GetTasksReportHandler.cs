using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.IClientGrpc.User;
using Microsoft.Data.SqlClient;

namespace _4EPlatform.Application.Features.OperationalReports.TasksReport
{
    public class GetTasksReportHandler(
    IUnitOfWork _unitOfWork,
    IUserClient _userClient,
    IStringLocalizer<SharedResource> _stringLocalizer
) : IRequestHandler<GetTasksReportQuery, Result<GetTasksReportResponse>>
    {
        /// <summary>
        /// Generates a tasks report based on the specified report type and query parameters.
        /// </summary>
        /// <param name="request">The query parameters for generating the tasks report.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the generated tasks report response.</returns>
        public async Task<Result<GetTasksReportResponse>> Handle(
            GetTasksReportQuery request,
            CancellationToken cancellationToken)
        {
            var response = new GetTasksReportResponse();

            if (request.ReportType == TasksReportType.Members)
            {
                await using var reader =
                    await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
                        "dbo.usp_GetMembersTasksReport",

                        new SqlParameter(
                            "@BlogType",
                            request.BlogType ?? (object)DBNull.Value),

                        new SqlParameter(
                            "@BlogNameSearch",
                            string.IsNullOrWhiteSpace(request.BlogNameSearch)
                                ? (object)DBNull.Value
                                : request.BlogNameSearch),

                        new SqlParameter(
                            "@BlogId",
                            request.BlogId ?? (object)DBNull.Value),

                        new SqlParameter(
                            "@StageType",
                            request.StageType ?? (object)DBNull.Value),

                        new SqlParameter(
                            "@UserId",
                            request.UserId.HasValue ? (object)request.UserId.Value : DBNull.Value),

                        new SqlParameter(
                            "@PageIndex",
                            request.PageIndex),

                        new SqlParameter(
                            "@PageSize",
                            request.PageSize)
                    );

                var members =
                    await reader.ReadNextAsync<MemberTasksReportDto>();

                var stages =
                    await reader.ReadNextAsync<MemberStageDto>();

                var paginationResult =
                    await reader.ReadNextAsync<ResponsePagination>();

                // Get members' information from User gRPC service
                if (members.Any())
                {
                    var userIds = members
                        .Select(x => x.MemberId.ToString())
                        .Distinct()
                        .ToList();

                    var usersInfo = await _userClient.GetUsersByIds(userIds);

                    var usersInfoDictionary = usersInfo
                        .Where(u => Guid.TryParse(u.UserId, out _))
                        .ToDictionary(
                            u => Guid.Parse(u.UserId),
                            u => u
                        );

                    foreach (var member in members)
                    {
                        if (usersInfoDictionary.TryGetValue(
                            member.MemberId,
                            out var userData))
                        {
                            member.MemberName = string.Join(
                                " ",
                                new[]
                                {
                                    userData.FirstName,
                                    userData.SecondName,
                                    userData.ThirdName,
                                    userData.FourthName
                                }.Where(name =>
                                    !string.IsNullOrWhiteSpace(name))
                            );
                        }
                    }
                }

                // Map Stages to Members
                var stagesDictionary = stages
                    .GroupBy(x => x.ReportId)
                    .ToDictionary(
                        x => x.Key,
                        x => x.ToList()
                    );

                foreach (var member in members)
                {
                    if (stagesDictionary.TryGetValue(
                        member.ReportId,
                        out var memberStages))
                    {
                        member.Stages = memberStages;
                    }
                }

                var pagination = paginationResult.FirstOrDefault()
                    ?? new ResponsePagination
                    {
                        PageIndex = request.PageIndex,
                        PageSize = request.PageSize,
                        TotalItems = 0,
                        TotalPages = 0
                    };

                response.Members = members;

                response.PageIndex = pagination.PageIndex;
                response.PageSize = pagination.PageSize;
                response.TotalItems = pagination.TotalItems;
                response.TotalPages = pagination.TotalPages;
            }
            else if (request.ReportType == TasksReportType.Stages)
            {
                await using var reader =
                    await _unitOfWork.ExecuteStoredProcedureMultiResultAsync(
                        "dbo.usp_GetTeamsTasksReport",

                        new SqlParameter(
                            "@BlogType",
                            request.BlogType ?? (object)DBNull.Value),

                        new SqlParameter(
                            "@BlogNameSearch",
                            string.IsNullOrWhiteSpace(request.BlogNameSearch)
                                ? (object)DBNull.Value
                                : request.BlogNameSearch),

                        new SqlParameter(
                            "@BlogId",
                            request.BlogId ?? (object)DBNull.Value),

                        new SqlParameter(
                            "@StageType",
                            request.StageType ?? (object)DBNull.Value),

                        new SqlParameter(
                            "@StageId",
                            request.StageId ?? (object)DBNull.Value),

                        new SqlParameter(
                            "@PageIndex",
                            request.PageIndex),

                        new SqlParameter(
                            "@PageSize",
                            request.PageSize)
                    );

                var dbStages =
                    await reader.ReadNextAsync<TeamTasksReportDbDto>();

                var stages = dbStages.Select(x => new TeamTasksReportDto
                {
                    StageId = x.StageId,
                    StageType = x.TeamType,
                    BlogId = x.BlogId,
                    BlogName = x.BlogName,
                    BlogType = x.BlogType,
                    PublishType = x.PublishType,
                    TaskCount = x.TaskCount,
                    CompletedCount = x.CompletedCount,
                    CompletionPercentage = x.CompletionPercentage
                }).ToList();

                var paginationResult =
                    await reader.ReadNextAsync<ResponsePagination>();

                var pagination = paginationResult.FirstOrDefault()
                    ?? new ResponsePagination
                    {
                        PageIndex = request.PageIndex,
                        PageSize = request.PageSize,
                        TotalItems = 0,
                        TotalPages = 0
                    };

                response.Stages = stages;

                response.PageIndex = pagination.PageIndex;
                response.PageSize = pagination.PageSize;
                response.TotalItems = pagination.TotalItems;
                response.TotalPages = pagination.TotalPages;
            }

            return Result<GetTasksReportResponse>.Success(
                response,
                _stringLocalizer["RetrievedSuccessfully"]);
        }
    }
}