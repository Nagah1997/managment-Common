using _4EPlatform.Application.Features.VacationsFeatures.Validation;
using _4EPlatform.Application.IClientGrpc.Org;
using _4EPlatform.Application.IClientGrpc.User;
using _4EPlatform.Domain.Models.Vacations;

namespace _4EPlatform.Application.Features.VacationsFeatures.Command.EditVacation
{
    public class EditVacationHandler : IRequestHandler<EditVacationCommand, Result<EditVacationResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;
        private readonly IUserClient _userClient;
        private readonly IOrgClient _orgClient;
        public EditVacationHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IUserClient userClient, IOrgClient orgClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
            _userClient = userClient;
            _orgClient = orgClient;
        }

        /// <summary>
        /// Validates and updates an existing vacation according to its current status
        /// and the requested vacation dates.
        /// </summary>
        /// <param name="request">
        /// Contains the vacation identifier and the updated vacation information.
        /// </param>
        /// <param name="cancellationToken">
        /// A token used to cancel the operation.
        /// </param>
        /// <returns>
        /// A result indicating whether the vacation was updated successfully.
        /// </returns>

        public async Task<Result<EditVacationResponse>> Handle(EditVacationCommand request, CancellationToken cancellationToken)
        {
            var validator = new EditVacationValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request.Request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));


            var vacation = await _unitOfWork.Repository<UserVacation>().GetAllAsNoTracking(a => a.Id == request.Request.VacationId).FirstOrDefaultAsync();

            if (vacation == null)
                return Result<EditVacationResponse>.NotFound(_sharedLocalizer["VacationNotFound"]);

            if (vacation.StartDate < DateTime.UtcNow && vacation.EndDate >= DateTime.UtcNow)
            {
                vacation.EndDate = request.Request.NewEndDate ?? vacation.EndDate;
                vacation.TitleName = string.IsNullOrWhiteSpace(request.Request.TitleName) ? vacation.TitleName : request.Request.TitleName;

                await _unitOfWork.Repository<UserVacation>().UpdateAsync(vacation);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return Result<EditVacationResponse>.Success(new EditVacationResponse(), _sharedLocalizer["UpdatedSuccessfully"]);
            }
            else
            {
                if (vacation.StartDate < DateTime.UtcNow)
                    return Result<EditVacationResponse>.Forbidden(_sharedLocalizer["VacationStartDateIsMissed"]);

                vacation.StartDate = request.Request.NewStartDate ?? vacation.StartDate;
                vacation.EndDate = request.Request.NewEndDate ?? vacation.EndDate;
                vacation.TitleName = string.IsNullOrWhiteSpace(request.Request.TitleName) ? vacation.TitleName : request.Request.TitleName;

                await _unitOfWork.Repository<UserVacation>().UpdateAsync(vacation);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return Result<EditVacationResponse>.Success(
           new EditVacationResponse(),
         _sharedLocalizer["UpdatedSuccessfully"]);
            }
        }
    }
}
