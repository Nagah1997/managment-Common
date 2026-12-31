using _4EPlatform.Application.IClientGrpc.Org;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Domain.Models.Vacations;
using ControlPanel.UserManagement.Protos.Bog;

namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetAll
{
    public class GetAllUserVacationeHandler
        : IRequestHandler<GetAllUserVacationQuery, Result<GetAllUserVacationResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IUserClient _userClient;
        private readonly IOrgClient _orgClient;

        public GetAllUserVacationeHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IUserClient userClient,
            IOrgClient orgClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _userClient = userClient;
            _orgClient = orgClient;
        }
        /// <summary>
        /// Retrieves paginated user vacation data, applying the requested
        /// user, role, date, and vacation status filters.
        /// </summary>
        /// <param name="request">
        /// Contains the pagination settings and filtering criteria used to retrieve
        /// the user vacation data.
        /// </param>
        /// <param name="cancellationToken">
        /// A token used to cancel the asynchronous operation.
        /// </param>
        /// <returns>
        /// A result containing the paginated user vacation response.
        /// </returns>

        public async Task<Result<GetAllUserVacationResponse>> Handle(
            GetAllUserVacationQuery request,
            CancellationToken cancellationToken)
        {
            var pageNumber = request.requestdto.PageNumber;
            var pageSize = request.requestdto.PageSize;

            var hasVacationFilters =
                request.requestdto.StartDate.HasValue ||
                request.requestdto.EndDate.HasValue ||
                request.requestdto.UserVacationStatues?.Any() == true;

            if (hasVacationFilters)
            {
                return await HandleWithVacationFilters(
                    request,
                    pageNumber,
                    pageSize,
                    cancellationToken);
            }

            return await HandleWithoutVacationFilters(
                request,
                pageNumber,
                pageSize,
                cancellationToken);
        }

        // =========================================================
        // WITHOUT VACATION FILTERS
        //
        // 1. User Management -> get paginated users
        // 2. DB -> get vacations ONLY for these users
        // 3. Organization -> batch call
        // 4. Build DTO
        // =========================================================

        private async Task<Result<GetAllUserVacationResponse>> HandleWithoutVacationFilters(
            GetAllUserVacationQuery request,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var usersResponse =
                await _userClient.GetUsersByIdsFilterAndPaginge(
                    new GetUsersRequest
                    {
                        PageSize = pageSize,
                        PageNumber = pageNumber,

                        SearchText =
                            request.requestdto.userName ??
                            string.Empty,

                        UserIds =
                        {
                            request.requestdto.UserIds?
                                .Select(x => x.ToString())
                                .ToArray()
                                ?? Array.Empty<string>()
                        },

                        RoleIds =
                        {
                            request.requestdto.RoleIds?
                                .Select(x => x.ToString())
                                .ToArray()
                                ?? Array.Empty<string>()
                        }
                    });

            if (usersResponse == null ||
                usersResponse.Users == null ||
                usersResponse.Users.Count == 0)
            {
                return EmptyResponse(
                    pageNumber,
                    pageSize);
            }

            // -----------------------------------------------------
            // Only IDs from current page
            // -----------------------------------------------------

            var userIds = usersResponse.Users
                .Where(x => Guid.TryParse(x.Id, out _))
                .Select(x => Guid.Parse(x.Id))
                .ToList();

            // -----------------------------------------------------
            // Get latest vacation for current page users only
            // -----------------------------------------------------

            var vacationInfo =
                await GetVacationInfo(
                    userIds,
                    request.requestdto,
                    cancellationToken);

            // -----------------------------------------------------
            // Calculate status of latest vacation
            // -----------------------------------------------------

            var today = DateTime.Now;

            var vacationInfoWithStatus = vacationInfo.Select(x => new VacationInfoWithStatus { Info = x, Status = GetVacationStatus(x.StartDate, x.EndDate, today) }).ToList();

            // -----------------------------------------------------
            // Build response
            // -----------------------------------------------------

            var result =
                await BuildVacationDtos(
                    usersResponse,
                    vacationInfoWithStatus);

            var totalItems = usersResponse.TotalCount;

            var totalPages =
                pageSize > 0
                    ? (int)Math.Ceiling(
                        totalItems / (double)pageSize)
                    : 0;

            return SuccessResponse(
                result,
                pageNumber,
                pageSize,
                totalItems,
                totalPages);
        }

        // =========================================================
        // WITH VACATION FILTERS
        //
        // Important:
        // DO NOT paginate UserVacation before GroupBy.
        //
        // We first find the latest vacation per user,
        // then calculate status/filter,
        // then send matching users to User Management.
        // =========================================================

        private async Task<Result<GetAllUserVacationResponse>> HandleWithVacationFilters(
            GetAllUserVacationQuery request,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            // =========================================================
            // 1. Get all vacations for requested users
            // =========================================================

            var vacationQuery =
                _unitOfWork
                    .Repository<UserVacation>()
                    .GetAllAsNoTracking(x => true);

            // UserIds filter
            if (request.requestdto.UserIds?.Any() == true)
            {
                vacationQuery = vacationQuery.Where(x =>
                    request.requestdto.UserIds.Contains(x.UserId));
            }

            // =========================================================
            // 2. Get LAST vacation for each user FIRST
            // =========================================================
            var vacationInfo = await vacationQuery
                .GroupBy(x => x.UserId).Select(g => new VacationInfo
                {
                    UserId = g.Key,
                    VacationCount = g.Count(),
                    StartDate = g.Max(x => x.StartDate),
                    EndDate = g.Where(x => x.StartDate == g.Max(v => v.StartDate)).Select(x => x.EndDate).FirstOrDefault()
                }).ToListAsync(cancellationToken);


            if (vacationInfo.Count == 0)
                return EmptyResponse(pageNumber, pageSize);

            // =========================================================
            // 3. Calculate status of LAST vacation
            // =========================================================

            var today = DateTime.Now;

            var vacationInfoWithStatus =
                vacationInfo
                    .Select(x => new VacationInfoWithStatus
                    {
                        Info = x,

                        Status = GetVacationStatus(
                            x.StartDate,
                            x.EndDate,
                            today)
                    })
                    .ToList();

            // =========================================================
            // 4. FILTER BY STATUS OF LAST VACATION
            // =========================================================

            if (request.requestdto.UserVacationStatues?.Any() == true)
            {
                vacationInfoWithStatus =
                    vacationInfoWithStatus
                        .Where(x =>
                            x.Status.HasValue &&
                            request.requestdto.UserVacationStatues.Contains(
                                x.Status.Value))
                        .ToList();
            }

            if (vacationInfoWithStatus.Count == 0)
            {
                return EmptyResponse(
                    pageNumber,
                    pageSize);
            }

            // =========================================================
            // 5. DATE FILTER
            //
            // IMPORTANT:
            // Date filter is also applied to LAST vacation
            // =========================================================

            if (request.requestdto.StartDate.HasValue)
            {
                vacationInfoWithStatus =
                    vacationInfoWithStatus
                        .Where(x =>
                            x.Info.EndDate >=
                            request.requestdto.StartDate.Value)
                        .ToList();
            }

            if (request.requestdto.EndDate.HasValue)
            {
                vacationInfoWithStatus =
                    vacationInfoWithStatus
                        .Where(x =>
                            x.Info.StartDate <=
                            request.requestdto.EndDate.Value)
                        .ToList();
            }

            if (vacationInfoWithStatus.Count == 0)
            {
                return EmptyResponse(
                    pageNumber,
                    pageSize);
            }

            // =========================================================
            // 6. User IDs
            // =========================================================

            var vacationUserIds =
                vacationInfoWithStatus
                    .Select(x => x.Info.UserId.ToString())
                    .ToArray();

            // =========================================================
            // 7. Get users from User Management
            // =========================================================

            var usersResponse =
                await _userClient.GetUsersByIdsFilterAndPaginge(
                    new GetUsersRequest
                    {
                        PageSize = pageSize,

                        PageNumber = pageNumber,

                        SearchText =
                            request.requestdto.userName ??
                            string.Empty,

                        UserIds =
                        {
                    vacationUserIds
                        },

                        RoleIds =
                        {
                    request.requestdto.RoleIds?
                        .Select(x => x.ToString())
                        .ToArray()
                        ?? Array.Empty<string>()
                        }
                    });

            if (usersResponse == null ||
                usersResponse.Users == null ||
                usersResponse.Users.Count == 0)
            {
                return EmptyResponse(
                    pageNumber,
                    pageSize);
            }

            // =========================================================
            // 8. Build DTO
            // =========================================================

            var result =
                await BuildVacationDtos(
                    usersResponse,
                    vacationInfoWithStatus);

            // =========================================================
            // 9. Pagination
            // =========================================================

            var totalItems =
                usersResponse.TotalCount;

            var totalPages =
                pageSize > 0
                    ? (int)Math.Ceiling(
                        totalItems / (double)pageSize)
                    : 0;

            return SuccessResponse(
                result,
                pageNumber,
                pageSize,
                totalItems,
                totalPages);
        }
        // =========================================================
        // GET VACATION INFO
        //
        // Gets ONLY the users from the current page.
        //
        // SQL performs:
        // GroupBy(UserId)
        // Count()
        // Latest StartDate
        // Latest EndDate
        // =========================================================

        private async Task<List<VacationInfo>> GetVacationInfo(List<Guid> userIds, GetAllUserVacationRequest request, CancellationToken cancellationToken)
        {
            if (userIds.Count == 0)
            {
                return [];
            }

            var vacationQuery = _unitOfWork.Repository<UserVacation>().GetAllAsNoTracking(x => userIds.Contains(x.UserId));

            // -----------------------------------------------------
            // Date filters
            // -----------------------------------------------------

            if (request.StartDate.HasValue)
            {
                vacationQuery = vacationQuery.Where(x => x.EndDate >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                vacationQuery = vacationQuery.Where(x => x.StartDate <= request.EndDate.Value);
            }

            // -----------------------------------------------------
            // Latest vacation per user
            // -----------------------------------------------------

            return await vacationQuery
                .GroupBy(x => x.UserId)
                .Select(g =>
                    new VacationInfo
                    {
                        UserId = g.Key,

                        VacationCount = g.Count(),

                        StartDate = g.OrderByDescending(x => x.StartDate).Select(x => (DateTime?)x.StartDate).FirstOrDefault(),

                        EndDate = g.OrderByDescending(x => x.StartDate).Select(x => (DateTime?)x.EndDate).FirstOrDefault()
                    })
                .ToListAsync(cancellationToken);
        }

        // =========================================================
        // BUILD DTO
        // =========================================================

        private async Task<List<GetAllUserVacationDto>> BuildVacationDtos(
            GetUsersResponse usersResponse,
            List<VacationInfoWithStatus> vacationInfo)
        {
            // -----------------------------------------------------
            // User IDs
            // -----------------------------------------------------

            var userIds = usersResponse.Users.Where(x => Guid.TryParse(x.Id, out _)).Select(x => x.Id).ToList();

            // -----------------------------------------------------
            // Organization batch call
            // -----------------------------------------------------

            var orgs = await _orgClient.GetOrgsByUserIds(userIds);

            // -----------------------------------------------------
            // Organization dictionary
            // -----------------------------------------------------

            var orgDic = orgs.Where(x => Guid.TryParse(x.MebmerId, out _))
                             .GroupBy(x => Guid.Parse(x.MebmerId))
                             .ToDictionary(x => x.Key, x => x.First());

            // -----------------------------------------------------
            // Vacation dictionary
            //
            // UserId -> Latest Vacation + Status
            // -----------------------------------------------------

            var vacationDic = vacationInfo.GroupBy(x => x.Info.UserId).ToDictionary(x => x.Key, x => x.First());

            var result = new List<GetAllUserVacationDto>(usersResponse.Users.Count);

            // -----------------------------------------------------
            // Build DTO
            // -----------------------------------------------------

            foreach (var user in usersResponse.Users)
            {
                if (!Guid.TryParse(user.Id, out var userId))
                { continue; }

                vacationDic.TryGetValue(userId, out var vacation);

                orgDic.TryGetValue(userId, out var organization);

                result.Add(new GetAllUserVacationDto
                {
                    UserId = user.Id,

                    UserName = user.UserName,

                    ImageUrl = user.ImageUrl,

                    FirstName = user.FirstName,

                    ScoendName = user.SecondName,

                    ThirdName = user.ThirdName,

                    FourthName = user.FourthName,

                    Email = user.Email,

                    // -------------------------------------------------
                    // Roles
                    // -------------------------------------------------

                    userRoleDTO = user.RoleIds?.Select(role => new UserRoleDTO
                    {
                        Id = role.RoleId,
                        nameAr = role.RoleNameAr,
                        nameEn = role.RoleNameEn
                    }).ToList() ?? [],

                    // -------------------------------------------------
                    // Vacation
                    // -------------------------------------------------

                    infoVacation = vacation == null ? null : new InfoVacation
                    {
                        UserId = vacation.Info.UserId,

                        CountVacationS = vacation.Info.VacationCount,

                        StartDate = vacation.Info.StartDate,

                        EndDate = vacation.Info.EndDate,

                        LastVacation = vacation.Info.StartDate,

                        userVacationStatues = vacation.Status
                    },

                    // -------------------------------------------------
                    // Organization
                    // -------------------------------------------------

                    OrganizationNameAr = organization?.OrgNameAr,

                    OrganizationNameEn = organization?.OrgNameEn,

                    // -------------------------------------------------
                    // Latest Vacation Status
                    // -------------------------------------------------

                    VacationStatus = vacation?.Status
                });
            }

            return result;
        }

        // =========================================================
        // VACATION STATUS
        // =========================================================

        private static UserVacationStatues? GetVacationStatus(DateTime? startDate, DateTime? endDate, DateTime today)
        {
            if (!startDate.HasValue ||
                !endDate.HasValue)
            {
                return null;
            }

            // -----------------------------------------------------
            // Vacation finished
            // -----------------------------------------------------

            if (endDate.Value < today)
            {
                return UserVacationStatues.Finshed;
            }

            // -----------------------------------------------------
            // Vacation hasn't started
            // -----------------------------------------------------

            if (startDate.Value > today)
            {
                return UserVacationStatues.NotSatart;
            }

            return UserVacationStatues.InProgress;
        }

        // =========================================================
        // EMPTY RESPONSE
        // =========================================================

        private Result<GetAllUserVacationResponse> EmptyResponse(int pageNumber, int pageSize)
        {
            return Result<GetAllUserVacationResponse>.Success(new GetAllUserVacationResponse
            {
                dto = [],

                PageSize = pageSize,

                PageIndex = pageNumber,

                TotalItems = 0,

                TotalPages = 0
            },
                _sharedLocalizer["NotFound"]);
        }

        // =========================================================
        // SUCCESS RESPONSE
        // =========================================================

        private Result<GetAllUserVacationResponse> SuccessResponse(
            List<GetAllUserVacationDto> dto, int pageNumber, int pageSize, int totalItems, int totalPages)
        {
            return Result<GetAllUserVacationResponse>.Success(new GetAllUserVacationResponse
            {
                dto = dto,

                PageSize = pageSize,

                PageIndex = pageNumber,

                TotalItems = totalItems,

                TotalPages = totalPages
            },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}