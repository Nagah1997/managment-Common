using _4EPlatform.Application.Features.VacationsFeatures.Validation;
using _4EPlatform.Application.IClientGrpc.Notification;
using _4EPlatform.Application.IClientGrpc.Org;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Domain.Models.Vacations;

namespace _4EPlatform.Application.Features.VacationsFeatures.Command.DeleteVacation
{
    public class DeleteVacationHandler : IRequestHandler<DeleteVacationCommand, Result<DeleteVacationResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;
        private readonly IUserClient _userClient;
        private readonly IOrgClient _orgClient;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;


        public DeleteVacationHandler(IUnitOfWork unitOfWork, IHttpContextAccessor _httpContextAccessor, IStringLocalizer<SharedResource> sharedLocalizer, IUserClient userClient, IOrgClient orgClient, INotificationClient notificationClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
            _userClient = userClient;
            _orgClient = orgClient;
            _notificationClient = notificationClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        }
        /// <summary>
        /// Validates and deletes a vacation that has not started yet,
        /// then sends a notification to the vacation owner.
        /// </summary>
        /// <param name="request">
        /// Contains the vacation identifier to be deleted.
        /// </param>
        /// <param name="cancellationToken">
        /// A token used to cancel the operation.
        /// </param>
        /// <returns>
        /// A result indicating whether the vacation was deleted successfully.
        /// </returns>
        public async Task<Result<DeleteVacationResponse>> Handle(DeleteVacationCommand request, CancellationToken cancellationToken)
        {
            var validator = new DeleteVacationValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request.Request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));


            var vacation = await _unitOfWork.Repository<UserVacation>().GetAllAsNoTracking(a => a.Id == request.Request.VacationId).FirstOrDefaultAsync();

            if (vacation == null)
                return Result<DeleteVacationResponse>.NotFound(_sharedLocalizer["VacationNotFound"]);
            if (vacation.StartDate < DateTime.UtcNow)
                return Result<DeleteVacationResponse>.Forbidden(_sharedLocalizer["cantBeDeleteVacationInprogress"]);

            vacation.State = State.Deleted;
            var ReceiverId = vacation.UserId;
            await _unitOfWork.Repository<UserVacation>().UpdateAsync(vacation);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            //var notification = new SendDynamicNotificationsDto
            //{
            //    actionType = ActionType.DeleteMemberLeave,
            //    Date = DateTime.UtcNow,
            //    ActionUrl = $"",  //// vacation url to view the vacation details
            //    CardType = CardType.Leaves,
            //    Receivers = new List<ReceiverDto>
            //    {
            //        new ReceiverDto
            //        {
            //            ReceiverId = ReceiverId.ToString().ToLower(),
            //        }
            //    },
            //    ReportTitle = "تم إلغاء الإجازة المسجلة لكم وإعادة تنشيط حسابكم في النظام",
            //    SenderId = _loggedInUser,
            //    SendSignalR = true,
            //    WorkspaceKey = 2011,
            //    DynamicFields = new List<DynamicFieldDto>
            //    {
            //        new DynamicFieldDto
            //        {
            //            FieldTitle  = "VacationTitle",
            //            FieldValue = vacation.TitleName,
            //        },
            //        new DynamicFieldDto
            //        {
            //            FieldTitle = "VacationId",
            //            FieldValue = vacation.Id.ToString(),
            //        },
            //        new DynamicFieldDto
            //        {
            //            FieldTitle = "VacationDate",
            //            FieldValue = vacation.CreatedOn.ToString("yyyy-MM-dd")
            //        },
            //        new DynamicFieldDto
            //        {
            //            FieldTitle = "VacationTime",
            //            FieldValue = vacation.CreatedOn.ToString("HH:mm:ss")
            //        }
            //    }

            //};
            //var notifiyresult = await _notificationClient.sendDynamicNotifications(notification);

            return Result<DeleteVacationResponse>.Success(new DeleteVacationResponse(), _sharedLocalizer["DeletedSuccessfully"]);

        }
    }
}
