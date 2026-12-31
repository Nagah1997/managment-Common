using _4EPlatform.Application.Features.VacationsFeatures.Query.GetAll;
using _4EPlatform.Application.IClientGrpc.Org;
using _4EPlatform.Application.Protos.VacationsProto;
using _4EPlatform.Domain.Models.Vacations;
using LinqKit;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace _4EPlatform.Application.Services.Vacations
{
    public class VacationsService(IUnitOfWork _unitOfWork, ILogger<VacationsService> _logger, IOrgClient _orgClient) : VacationsProtoService.VacationsProtoServiceBase
    {

        public async override Task<ResponseGetVacationsByUserId> GetVacationsByUserId(RequestGetVacationsByUserId request, ServerCallContext context)
        {
            try
            {
                var userIds = request.UserId
                    .Select(a => Guid.TryParse(a, out Guid userid) ? userid : Guid.Empty)
                    .Where(d => d != Guid.Empty)
                    .ToList();

                var response = new ResponseGetVacationsByUserId();

                DateTime? fromDate = string.IsNullOrEmpty(request.FromDataTime) ? null : ParseDate(request.FromDataTime);
                DateTime? toDate = string.IsNullOrEmpty(request.ToDataTime) ? null : ParseDate(request.ToDataTime);

                var vacationsQuery = _unitOfWork
                    .Repository<UserVacation>()
                    .GetAllAsNoTracking(v => userIds.Contains(v.UserId));

                if (fromDate.HasValue)
                    vacationsQuery = vacationsQuery.Where(v => v.EndDate >= fromDate.Value);

                if (toDate.HasValue)
                    vacationsQuery = vacationsQuery.Where(v => v.StartDate <= toDate.Value);

                var vacations = await vacationsQuery
                    .Select(a => new VacationProtoDto
                    {
                        UserId = a.UserId.ToString(),
                        StartDate = a.StartDate.ToString(),
                        EndDate = a.EndDate.ToString(),
                        TitleName = a.TitleName ?? "",
                        Description = a.Description ?? "",
                        CreatedOn = a.CreatedOn.ToString()
                    })
                    .ToListAsync();

                response.Vacations.AddRange(vacations);
                return response;
            }
            catch (RpcException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in GetVacationsByUserId");
                throw new RpcException(new Status(StatusCode.Internal, "An internal error occurred while processing your request."));
            }
        }
        public override async Task<ResponseGetVacationsByUserIds> GetVacationsByUserIds(RequestGetVacationsByUserIds request, ServerCallContext context)
        {
            try
            {
                var requestdto = new GetAllUserVacationRequest
                {
                    UserVacationStatues = request.UserVacationStatues.Select(a => (UserVacationStatues)a).ToList(),
                    StartDate = string.IsNullOrEmpty(request.StartDate) ? null : DateTime.Parse(request.StartDate),
                    EndDate = string.IsNullOrEmpty(request.EndDate) ? null : DateTime.Parse(request.EndDate),
                };
                var expression = await Filter(requestdto);

                var vacationDtos = await _unitOfWork.Repository<UserVacation>()
                    .GetAllAsNoTracking(expression)
                    .GroupBy(x => x.UserId)
                    .Select(group => new VacationProtoDtoByUserIds()
                    {
                        UserId = group.Key.ToString(),
                        CountVacationS = group.Count(),
                        LastVacation = group.OrderByDescending(v => v.StartDate).Select(a => a.StartDate.ToString()).FirstOrDefault() ?? string.Empty,
                        StartDate = group.OrderByDescending(v => v.StartDate).Select(a => a.StartDate.ToString()).FirstOrDefault() ?? string.Empty,
                        EndDate = group.OrderByDescending(v => v.StartDate).Select(a => a.EndDate.ToString()).FirstOrDefault() ?? string.Empty,
                    })
                    .ToListAsync();

                var orgs = await _orgClient.GetOrgsByUserIds(vacationDtos.Select(x => x.UserId.ToString()).ToList());
                var orgDict = orgs.ToDictionary(o => o.MebmerId, o => o);
                foreach (var vacation in vacationDtos)
                {
                    var org = orgDict.TryGetValue(vacation.UserId, out var organization) ? organization : null;
                    if (org != null)
                    {
                        vacation.OrganizationNameAr = org.OrgNameAr;
                        vacation.OrganizationNameEn = org.OrgNameEn;
                    }
                }
                return new ResponseGetVacationsByUserIds
                {
                    Vacations = { vacationDtos }
                };
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "An unexpected error occurred in GetOverlappingVacations");
                throw new RpcException(new Status(StatusCode.Internal, "An internal error occurred while processing your request."));
            }

        }
        public override async Task<ResponseGetVacationsByUserId> GetNexVacationsByUserIds(RequestIds request, ServerCallContext context)
        {
           
            var today = DateTime.Now;

            var Ids = request.UserId.Select(a => Guid.TryParse(a, out Guid guid) ? guid : Guid.Empty).ToList();

            var response = new ResponseGetVacationsByUserId();

            if (Ids == null || !Ids.Any() )
                return await Task.FromResult(response);
          
            var earliestVacationIds = await _unitOfWork
                .Repository<UserVacation>()
                .GetAllAsNoTracking(a => Ids.Contains(a.UserId) && a.StartDate > today)
                .GroupBy(a => a.UserId)
                .Select(a => new
                {
                    UserId = a.Key,
                    VacationId = a.OrderBy(v => v.StartDate)
                                  .Select(v => v.Id)
                                  .FirstOrDefault()
                })
                .ToListAsync();

            // Step 2: Get full details
            var vacationIds = earliestVacationIds?
                .Select(x => x.VacationId)
                .ToList();

            if (vacationIds == null || !vacationIds.Any())
                return response;

            var nexVacations = await _unitOfWork
                .Repository<UserVacation>()
                .GetAllAsNoTracking(a => vacationIds.Contains(a.Id))
                .Select(a => new VacationProtoDto
                {
                    UserId = a.UserId.ToString(),
                    StartDate = a.StartDate.ToString(),
                    EndDate = a.EndDate.ToString(),
                    TitleName = a.TitleName ?? "",
                    Description = a.Description ?? "",
                    CreatedOn = a.CreatedOn.ToString()
                })
                .ToListAsync();

            response.Vacations.AddRange(nexVacations);
            return await Task.FromResult(response);
        }
       
        private async Task<Expression<Func<UserVacation, bool>>> Filter(GetAllUserVacationRequest request)
        {
            Expression<Func<UserVacation, bool>> filter = x => true;


            if (request.UserVacationStatues != null && request.UserVacationStatues.Count > 0)
            {
                var today = DateTime.Now;

                filter = filter.And(x =>
                    (request.UserVacationStatues.Contains(UserVacationStatues.Finshed) && x.EndDate < today) ||
                    (request.UserVacationStatues.Contains(UserVacationStatues.NotSatart) && x.StartDate > today) ||
                    (request.UserVacationStatues.Contains(UserVacationStatues.InProgress) && x.StartDate <= today && x.EndDate >= today)
                );
            }
            if (request.StartDate != null)
            {
                filter = filter.And(x => x.StartDate >= request.StartDate);
            }
            if (request.EndDate != null)
            {
                filter = filter.And(x => x.EndDate <= request.EndDate);
            }

            return filter;


        }
        private static DateTime ParseDate(string dateStr)
        {
            if (string.IsNullOrEmpty(dateStr))
                return DateTime.UtcNow;

            if (DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                return parsed;

            if (DateTime.TryParse(dateStr, new CultureInfo("ar-EG"), DateTimeStyles.None, out parsed))
                return parsed;

            return DateTime.UtcNow;
        }
    }
}
