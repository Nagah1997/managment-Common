namespace _4EPlatform.Application.Features.SettingsFeatures.LKStudyFilterColumn.Queries.GetById
{
    public class GetStudyFilterColumnByIdQueryHandler(IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer) :
        IRequestHandler<GetStudyFilterColumnByIdQuery, Result<GetStudyFilterColumnByIdResponse>>
    {

        /// <summary>
        /// Handles the retrieval of a study filter column by its identifier.
        /// </summary>
        /// <param name="request">The query containing the identifier of the study filter column.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the study filter column details.</returns>

        public async Task<Result<GetStudyFilterColumnByIdResponse>> Handle(GetStudyFilterColumnByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Models.LookUp.LKStudyFilterColumn>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                            .Select(pt => new GetStudyFilterColumnByIdDto()
                            {
                                Id = pt.Id,
                                NameAr = pt.NameAr,
                                NameEn = pt.NameEn
                            }).FirstOrDefaultAsync() ?? new GetStudyFilterColumnByIdDto();



            return Result<GetStudyFilterColumnByIdResponse>
                .Success(new GetStudyFilterColumnByIdResponse() { Id = entity.Id },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
