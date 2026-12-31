namespace _4EPlatform.Application.Features.SettingsFeatures.LKTeamMemberType.Query.GetById
{
    internal class GetLKTeamMemberByIdHandler : IRequestHandler<GetLKTeamMemberByIdQuery, Result<GetLKTeamMemberTypeByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetLKTeamMemberByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Asynchronously retrieves a team member type by identifier and returns the result wrapped in a response
        /// object.
        /// </summary>
        /// <param name="request">The query containing the identifier of the team member type to retrieve.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the team member type data.</returns>
        public async Task<Result<GetLKTeamMemberTypeByIdResponse>> Handle(GetLKTeamMemberByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Models.LookUp.LKTeamMemberType>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                           .Select(pt => new LKTeamMemberDto()
                           {
                               Id = pt.Id,
                               NameAr = pt.NameAr,
                               NameEn = pt.NameEn,

                           }).FirstOrDefaultAsync() ?? new LKTeamMemberDto();



            return Result<GetLKTeamMemberTypeByIdResponse>
                .Success(new GetLKTeamMemberTypeByIdResponse() { Dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
