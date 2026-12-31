
using _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Command.Post
{
    public class PostLKTeamMemberTypeHandler : IRequestHandler<PostLKTeamMemberTypeCommand, Result<PostLKTeamMemberTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public PostLKTeamMemberTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Handles the creation of a new team member type and returns the result with the newly created ID.
        /// </summary>
        /// <param name="request">The command containing the data transfer object for the team member type to add.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the ID of the newly added team member type.</returns>
        public async Task<Result<PostLKTeamMemberTypeResponse>> Handle(PostLKTeamMemberTypeCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new PostLKLKTeamMemberTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = _mapper.Map<Domain.Models.LookUp.LKTeamMemberType>(request.Dto);


            await _unitOfWork.Repository<Domain.Models.LookUp.LKTeamMemberType>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<PostLKTeamMemberTypeResponse>.Success(
                   new PostLKTeamMemberTypeResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }

}
