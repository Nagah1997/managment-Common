using LinqKit;
using _4EPlatform.Domain.View;
using _4EPlatform.Application.Features.OperationalReports;

namespace _4EPlatform.Application.Helpers
{
    public class FilterParticipationsReport
    {
        public Result<Expression<Func<SharesListViewEntity, bool>>> BuildParticipationsReportFilter(ParticipationsReportQueryBase request)
        {
            Expression<Func<SharesListViewEntity, bool>> filter = x => true;

            if (request == null) return Result<Expression<Func<SharesListViewEntity, bool>>>.Success(filter);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                filter = filter.And(x => 
                    (x.ShareNumber != null && x.ShareNumber.Contains(request.Search)) ||
                    (x.CaseName != null && x.CaseName.Contains(request.Search)) ||
                    (x.CaseCode != null && x.CaseCode.Contains(request.Search)) ||
                    (x.StudyCode != null && x.StudyCode.Contains(request.Search)) ||
                    (x.UserName != null && x.UserName.Contains(request.Search))
                );
            }

            if (request.RefrencIds != null && request.RefrencIds.Any())
                filter = filter.And(x => x.RefrencId.HasValue && request.RefrencIds.Contains(x.RefrencId.Value));

            if (request.FromCreatedDate.HasValue)
                filter = filter.And(x => x.ShareDate >= request.FromCreatedDate.Value);

            if (request.ToCreatedDate.HasValue)
                filter = filter.And(x => x.ShareDate <= request.ToCreatedDate.Value);

            if (request.ShareCreators != null && request.ShareCreators.Any())
                filter = filter.And(x => x.CreatedBy.HasValue && request.ShareCreators.Contains(x.CreatedBy.Value));

            if (request.Orgs != null && request.Orgs.Any())
            {
                var orgPredicate = PredicateBuilder.New<SharesListViewEntity>(false);
                foreach (var orgId in request.Orgs)
                {
                    string orgIdStr = orgId.ToString();
                    orgPredicate = orgPredicate.Or(x => x.OrgIds != null && x.OrgIds.Contains(orgIdStr));
                }
                filter = filter.And(orgPredicate);
            }

            if (request.ShareStatus != null && request.ShareStatus.Any())
                filter = filter.And(x => request.ShareStatus.Contains(x.ReplyStatus));

            if (request.IsReminded.HasValue)
            {
                if (request.IsReminded.Value)
                {
                    filter = filter.And(x => x.ReminderSentCount > 0);
                }
                else
                {
                    filter = filter.And(x => x.ReminderSentCount == 0);
                }
            }

            if (request.IsCompletionRequested.HasValue)
            {
                if (request.IsCompletionRequested.Value)
                {
                    filter = filter.And(x => x.CompletionStatementRequestedCount > 0);
                }
                else
                {
                    filter = filter.And(x => x.CompletionStatementRequestedCount == 0);
                }
            }

            return Result<Expression<Func<SharesListViewEntity, bool>>>.Success(filter);
        }
    }
}
