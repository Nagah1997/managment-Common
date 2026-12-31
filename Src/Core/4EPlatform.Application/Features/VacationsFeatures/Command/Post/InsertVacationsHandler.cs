using _4EPlatform.Application.ClientGrpc.Notification;
using _4EPlatform.Application.Features.Notifications.DTO;
using _4EPlatform.Application.Features.VacationsFeatures.Validation;
using _4EPlatform.Application.IClientGrpc.Notification;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Domain.Models.Vacations;
using ControlPanel.UserManagement.Protos;

namespace _4EPlatform.Application.Features.VacationsFeatures.Command.Post
{
    public class InsertVacationsHandler : IRequestHandler<InsertVacationsCommand, Result<InsertVacationsResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly BackgroundNotificationClient _backgroundNotificationClient;
        private readonly IUserClient userClient;
        private readonly UserFilterService.UserFilterServiceClient _userFilterServiceClient;

        public InsertVacationsHandler(IUnitOfWork unitOfWork, IHttpContextAccessor _httpContextAccessor, BackgroundNotificationClient backgroundNotificationClient, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper, INotificationClient notificationClient, IUserClient userClient, UserFilterService.UserFilterServiceClient userFilterServiceClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _backgroundNotificationClient = backgroundNotificationClient;
            this.userClient = userClient;
            _userFilterServiceClient = userFilterServiceClient;
        }
        /// <summary>
        /// Validates and creates a new vacation, then sends a notification
        /// to the appropriate supervisor when required.
        /// </summary>
        /// <param name="request">
        /// Contains the vacation information to be created.
        /// </param>
        /// <param name="cancellationToken">
        /// A token used to cancel the operation.
        /// </param>
        /// <returns>
        /// A result containing the identifier of the created vacation.
        /// </returns>
        public async Task<Result<InsertVacationsResponse>> Handle(InsertVacationsCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new InsertValidationValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var entityMapping = _mapper.Map<UserVacation>(request.Dto);

            var LoginUserData = await userClient.GetUsersInfoByIds(_loggedInUser.ToString());

            await _unitOfWork.Repository<UserVacation>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();


            var Role = await _userFilterServiceClient.GetUserRoleTypeAsync(new GetUserRoleTypeRequest
            {
                UserId = request.Dto.UserId.ToString().ToLower()
            });


            DefaultUserType DefaultUserType = default;

            if (Role.RoleType.Any(role => role == "Participant" || role == "Certified" || role == "InternalConsultant" || role == "Study"))
            {
                DefaultUserType = DefaultUserType.Study;
            }
            else if (Role.RoleType.Any(role => role == "LegalStudy" || role == "Legalparticipant" || role == "LegalCertified" || role == "LegalRepresntor"))
            {
                DefaultUserType = DefaultUserType.Legal;
            }


            if (DefaultUserType == DefaultUserType.Study || DefaultUserType == DefaultUserType.Legal)
            {
                var supervisorType = DefaultUserType == DefaultUserType.Study ? TeamMemberType.SuperVisor : TeamMemberType.LegalSupervisor;


                var supervisor = await _unitOfWork.Repository<DefaultUser>().GetAllAsNoTracking(a => a.OrgType == DefaultUserType && a.TeamMemberType == supervisorType).Select(a => a.UserId).FirstOrDefaultAsync();


                var notification = new SendDynamicNotificationsDto
                {
                    actionType = ActionType.RegisterMemberLeave,
                    Date = DateTime.UtcNow,
                    ActionUrl = $"/shared-cards/user-profile/{entityMapping.UserId}",  //// vacation url to view the vacation details
                    CardType = CardType.Leaves,
                    Receivers = new List<ReceiverDto>
                {
                    new ReceiverDto
                    {
                        ReceiverId = supervisor.ToString().ToLower(),

                    }
                },
                    ReportTitle = "تم تسجيل إجازة جديدة للمستخدم لتعيين البديل عند الاقتضاء.",
                    SenderId = _loggedInUser,
                    SendSignalR = true,
                    WorkspaceKey = 2011,
                    DynamicFields = new List<DynamicFieldDto>
                {
                    new DynamicFieldDto
                    {
                        FieldTitle  = "اسم العضو",
                        FieldValue = LoginUserData.FirstName + " " +LoginUserData.SecondName + " " +LoginUserData.ThirdName ,
                    },
                    new DynamicFieldDto
                    {
                        FieldTitle = "تاريخ_البدء",
                        FieldValue = entityMapping.StartDate.ToString("yyyy-MM-dd")
                    },
                    new DynamicFieldDto
                    {
                        FieldTitle = "تاريخ_الانتهاء",
                        FieldValue = entityMapping.EndDate.ToString("yyyy-MM-dd")
                    },
                    new DynamicFieldDto
                    {
                        FieldTitle = "تاريخ_الحدث",
                        FieldValue = entityMapping.CreatedOn.ToString("yyyy-MM-dd")
                    },
                    new DynamicFieldDto
                    {
                        FieldTitle = "وقت_الحدث",
                        FieldValue = entityMapping.CreatedOn.ToString("HH:mm:ss")
                    }
                }

                };
                await _backgroundNotificationClient.SendDynamicNotifications(notification);
            }


            return Result<InsertVacationsResponse>.Success(
                   new InsertVacationsResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }


}
