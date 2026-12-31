namespace _4EPlatform.Application.Features.SettingsFeatures.SecretLevel.Query.GetById
{
    public class GetLK_ProjectByIdHandler : IRequestHandler<GetLK_SecretLevelByIdQuery, Result<GetLK_SecretLevelByIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetLK_ProjectByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Asynchronously retrieves a secret level by its identifier.
        /// </summary>
        /// <param name="request">The query containing the identifier of the secret level to retrieve.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A result containing the response with the secret level data.</returns>

        public async Task<Result<GetLK_SecretLevelByIdResponse>> Handle(GetLK_SecretLevelByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<LKSecretLevel>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                           .Select(pt => new SecretLevelByIdDto()
                           {
                               Id = pt.Id,
                               NameAr = pt.NameAr,
                               NameEn = pt.NameEn,
                               Color = pt.Color,
                               Weight = pt.Weight

                           }).FirstOrDefaultAsync() ?? new SecretLevelByIdDto();



            return Result<GetLK_SecretLevelByIdResponse>
                .Success(new GetLK_SecretLevelByIdResponse() { dto = entity },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }


}

