using _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Put
{
    public class PutLKTeamMemberTypeHandler : IRequestHandler<PutLLKTeamMemberTypeCommand, Result<PutLKTeamMemberTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;


        public PutLKTeamMemberTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Handles updating a team member type based on the provided command.
        /// </summary>
        /// <param name="request">The command containing update details for the team member type.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the update was successful, including any relevant messages.</returns>
        public async Task<Result<PutLKTeamMemberTypeResponse>> Handle(PutLLKTeamMemberTypeCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PutLKTeamMemberTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityToUpdate = _unitOfWork.Repository<Domain.Models.LookUp.LKTeamMemberType>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted).FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<PutLKTeamMemberTypeResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entityToUpdate.IsSeed)
            {
                return Result<PutLKTeamMemberTypeResponse>.Error(
                _sharedLocalizer["CanNotUpEditAsItAddByAdmin"]);
            }

            var entityMapp = _mapper.Map(request.dto, entityToUpdate);

            await _unitOfWork.Repository<Domain.Models.LookUp.LKTeamMemberType>().UpdateAsync(entityMapp);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PutLKTeamMemberTypeResponse>.Success(
                    new PutLKTeamMemberTypeResponse(),
                    _sharedLocalizer["UpdateSuccessfully"]);
        }

    }
}


