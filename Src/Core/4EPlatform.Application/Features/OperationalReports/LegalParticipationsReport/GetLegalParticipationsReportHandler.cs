using _4EPlatform.Domain.View;

namespace _4EPlatform.Application.Features.OperationalReports.LegalParticipationsReport
{
    public class GetLegalParticipationsReportHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _stringLocalizer
    ) : IRequestHandler<GetLegalParticipationsReportQuery, Result<GetLegalParticipationsReportResponse>>
    {

        /// <summary>
        /// Retrieves a paginated legal participations report based on the specified query parameters.
        /// </summary>
        /// <param name="request">The query parameters for filtering and paginating the legal participations report.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the legal participations report
        /// retrieval.</returns>

        public async Task<Result<GetLegalParticipationsReportResponse>> Handle(
            GetLegalParticipationsReportQuery request,
            CancellationToken cancellationToken)
        {
            var response = new GetLegalParticipationsReportResponse();

            var kpisQuery = _unitOfWork.ViewRepository<SharesKpiViewEntity>().GetAllNoTracking()
                .Where(x => x.Scope == 2);

            response.KPIs = await kpisQuery.ToListAsync(cancellationToken);

            var listQuery = _unitOfWork.ViewRepository<SharesListViewEntity>().GetAllNoTracking()
                .Where(x => x.Scope == 2);

            var filterBuilder = new Helpers.FilterParticipationsReport();
            var requestFilters = filterBuilder.BuildParticipationsReportFilter(request);

            if (!requestFilters.IsSuccess)
            {
                return Result<GetLegalParticipationsReportResponse>.Error(string.Join(", ", requestFilters.Errors));
            }

            listQuery = listQuery.Where(requestFilters.Value);

            var totalItems = await listQuery.CountAsync(cancellationToken);
            var items = await listQuery
                .OrderByDescending(x => x.ShareDate)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            response.Participations = items.Select(x => new LegalParticipationsReportDto
            {
                ShareNumber = x.ShareNumber,
                CreatedByRole = x.CreatedByRole,
                CaseName = x.CaseName,
                CaseCode = x.CaseCode,
                PleadingType = x.PleadingType,
                UserName = x.UserName,
                UserImageUrl = x.UserImageUrl,
                ShareDate = x.ShareDate,
                ReplyStatus = x.ReplyStatus,
                IsLate = x.IsLate,
                ReplyTimeHours = x.ReplyTimeHours,
                ReminderSentCount = x.ReminderSentCount,
                CompletionStatementRequestedCount = x.CompletionStatementRequestedCount,
                FinishDate = x.FinishDate,
                RefrencId = x.RefrencId,
                CreatedBy = x.CreatedBy,
                OrgsNames = !string.IsNullOrWhiteSpace(x.OrgsNames)
                    ? x.OrgsNames.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(o => o.Trim())
                        .Distinct()
                        .ToList()
                    : new List<string>()
            }).ToList();

            response.PageIndex = request.PageIndex;
            response.PageSize = request.PageSize;
            response.TotalItems = totalItems;
            response.TotalPages = (int)Math.Ceiling(totalItems / (double)request.PageSize);

            return Result<GetLegalParticipationsReportResponse>.Success(
                response,
                _stringLocalizer["RetrievedSuccessfully"]);
        }
    }
}
