using _4EPlatform.Application.IClientGrpc.Org;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Domain.View;

namespace _4EPlatform.Application.Features.OperationalReports.LegalParticipationsReport
{
    public class GetLegalParticipationsFilterOptionsHandler(
        IUnitOfWork _unitOfWork,
        IUserClient _userClient,
        IOrgClient _orgClient
    ) : IRequestHandler<GetLegalParticipationsFilterOptionsQuery, Result<LegalParticipationsFilterOptionsResponse>>
    {

        /// <summary>
        /// Retrieves filter options for legal participations, including reference IDs, possible creators,
        /// organizations, and KPI data.
        /// </summary>
        /// <param name="request">The query containing parameters for retrieving legal participations filter options.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing a result with legal participations filter
        /// options.</returns>

        public async Task<Result<LegalParticipationsFilterOptionsResponse>> Handle(
            GetLegalParticipationsFilterOptionsQuery request,
            CancellationToken cancellationToken)
        {
            var response = new LegalParticipationsFilterOptionsResponse();

            var listQuery = _unitOfWork.ViewRepository<SharesListViewEntity>().GetAllNoTracking()
                .Where(x => x.Scope == 2);

            var cases = await listQuery
                .Where(x => x.RefrencId.HasValue && !string.IsNullOrEmpty(x.CaseCode))
                .Select(x => new { Id = x.RefrencId.Value, Code = x.CaseCode, Name = x.CaseName })
                .Distinct()
                .ToListAsync(cancellationToken);

            response.ReferenceIds = cases.Select(c => new LegalReferenceIdOption
            {
                Id = c.Id,
                Code = c.Code!,
                Name = c.Name
            }).ToList();

            var creatorIdsStrings = await listQuery
                .Where(x => x.CreatedBy.HasValue)
                .Select(x => x.CreatedBy.Value.ToString())
                .Distinct()
                .ToListAsync(cancellationToken);

            if (creatorIdsStrings.Any())
            {
                var usersResponse = await _userClient.GetUsersByIds(creatorIdsStrings);
                response.PossibleCreators = usersResponse.Select(u => new UserOption
                {
                    Id = Guid.Parse(u.UserId),
                    FullName = u.FirstName + " " + u.SecondName
                }).ToList();
            }

            var orgIdsStrings = await listQuery
                .Where(x => !string.IsNullOrEmpty(x.OrgIds))
                .Select(x => x.OrgIds)
                .Distinct()
                .ToListAsync(cancellationToken);

            var orgIds = orgIdsStrings
                .Where(x => x != null)
                .SelectMany(x => x!.Split(',', StringSplitOptions.RemoveEmptyEntries))
                .Select(x => x.Trim())
                .Distinct()
                .ToList();

            if (orgIds.Any())
            {
                var orgsResponse = await _orgClient.GetOrgsByIds(orgIds);
                response.Organizations = orgsResponse.Select(o => new OrgOption
                {
                    Id = Guid.Parse(o.Id),
                    NameAr = o.NameAr,
                    NameEn = o.NameEn
                }).ToList();
            }

            var kpiEntity = await _unitOfWork.ViewRepository<SharesKpiViewEntity>().GetAllNoTracking()
                .FirstOrDefaultAsync(x => x.Scope == 2, cancellationToken);

            if (kpiEntity != null)
            {
                response.KPIs = new SharesKpiDto
                {
                    TotalShares = kpiEntity.TotalShares,
                    TotalShares_ChangePercent = kpiEntity.TotalShares_ChangePercent,
                    OnTimeReplyRate = kpiEntity.OnTimeReplyRate,
                    OnTimeReplyRate_ChangePercent = kpiEntity.OnTimeReplyRate_ChangePercent,
                    AverageReplyTime = kpiEntity.AverageReplyTime,
                    AverageReplyTime_ChangePercent = kpiEntity.AverageReplyTime_ChangePercent,
                    OverdueRepliesCount = kpiEntity.OverdueRepliesCount,
                    OverdueRepliesCount_ChangePercent = kpiEntity.OverdueRepliesCount_ChangePercent
                };
            }

            return Result<LegalParticipationsFilterOptionsResponse>.Success(response);
        }
    }
}
