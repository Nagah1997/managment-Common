using _4EPlatForm.Infrastrucure.StoredTables;
using Microsoft.Data.SqlClient;

namespace _4EPlatform.Application.Features.ClanderFeatures
{
    public class GetClanderHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _stringLocalizer
    ) : IRequestHandler<GetClanderQuery, Result<GetClanderResponse>>
    {
        /// <summary>
        /// Asynchronously retrieves calendar items for a specified month and year, grouped by date, for the given user.
        /// </summary>
        /// <param name="request">The query containing the month, year, and user ID for which to retrieve calendar items.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the grouped calendar items.</returns>
        public async Task<Result<GetClanderResponse>> Handle(GetClanderQuery request, CancellationToken cancellationToken)
        {
            var response = new GetClanderResponse();

            var result =
                await _unitOfWork.ExecuteStoredProcedureAsync<ClanderItemDto>(
                    "dbo.sp_Reports_GetUnifiedItems",

                    new SqlParameter(
                        "@Month",
                        request.Month),

                    new SqlParameter(
                        "@Year",
                        request.Year),

                    new SqlParameter(
                        "@UserId",
                        request.UserId)
                );

            var groupedItems = result
                .Where(x => x.RelevantDate.HasValue)
                .GroupBy(x => x.RelevantDate!.Value.Date)
                .OrderBy(x => x.Key)
                .Select(group => new ClanderItemsByDateDto
                {
                    Date = group.Key,

                    Count = group.Count(),

                    Items = group.ToList()
                })
                .ToList();

            response.Items = groupedItems;

            return Result<GetClanderResponse>
                .Success(
                    response,
                    _stringLocalizer["RetrievedSuccessfully"]);
        }
    }
}
