using _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Validations;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Command.Put
{
    public class EditLK_TemplateHandler : IRequestHandler<EditLK_TemplateCommand, Result<EditLK_TemplateResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;


        public EditLK_TemplateHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Asynchronously updates an existing template draft type after validating the request.
        /// </summary>
        /// <param name="request">The command containing the updated template draft type details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the template draft type was updated successfully.</returns>
        public async Task<Result<EditLK_TemplateResponse>> Handle(EditLK_TemplateCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new EditLK_TemplateDraftTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityToUpdate = _unitOfWork.Repository<TemplateDraftType>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted).FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<EditLK_TemplateResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var entityMapp = _mapper.Map(request.dto, entityToUpdate);

            await _unitOfWork.Repository<TemplateDraftType>().UpdateAsync(entityMapp);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<EditLK_TemplateResponse>.Success(
                    new EditLK_TemplateResponse(),
                    _sharedLocalizer["UpdateSuccessfully"]);
        }
    }
}

