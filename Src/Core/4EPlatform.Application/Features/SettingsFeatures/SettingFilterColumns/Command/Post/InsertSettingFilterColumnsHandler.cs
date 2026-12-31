using _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterColumns.Command.Post
{
    public class InsertSettingFilterColumnsHandler : IRequestHandler<InsertSettingFilterColumnCommand, Result<InsertSettingFilterColumnResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;

        public InsertSettingFilterColumnsHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Inserts a new setting filter column after validating the request and returns the result with the new
        /// column's ID.
        /// </summary>
        /// <param name="request">The command containing details for the setting filter column to insert.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response with the ID of the newly added setting filter column.</returns>

        public async Task<Result<InsertSettingFilterColumnResponse>> Handle(InsertSettingFilterColumnCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new InsertSettingFilterColumnValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityMapping = new SettingFilterColumn
            {
                SettingFilterId = request.Dto.SettingFilterId,
                NameAr = request.Dto.NameAr,
                NameEn = request.Dto.NameEn,
                Index = request.Dto.Index,
                IsVisible = request.Dto.IsVisible,
                IsSeed = false
            };

            await _unitOfWork.Repository<SettingFilterColumn>().AddAsync(entityMapping);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<InsertSettingFilterColumnResponse>.Success(
                   new InsertSettingFilterColumnResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["AddedSuccessfully"]);

        }

    }


}

