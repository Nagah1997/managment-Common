using _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Validation;

namespace _4EPlatform.Application.Features.SettingsFeatures.LkAttachmentTypes.Command.Put
{
    internal class EditLK_AttachmentTypeHandler : IRequestHandler<EditLK_AttachmentTypeCommand, Result<EditLK_AttachmentTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;


        public EditLK_AttachmentTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
        }

        /// <summary>
        /// Asynchronously updates an existing attachment type.
        /// </summary>
        /// <param name="request">The command containing the updated attachment type details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result indicating whether the attachment type was updated successfully.</returns>
        public async Task<Result<EditLK_AttachmentTypeResponse>> Handle(EditLK_AttachmentTypeCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new EditLK_AttachmentTypeValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var entityToUpdate = _unitOfWork.Repository<LkAttachmentType>().GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted).FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Result<EditLK_AttachmentTypeResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            //if (entityToUpdate.IsSeed)
            //{
            //    return Result<PutLK_StudyDirectionResponse>.Error(
            //    _sharedLocalizer["CanNotUpEditAsItAddByAdmin"]);
            //}

            var entityMapp = _mapper.Map(request.dto, entityToUpdate);

            await _unitOfWork.Repository<LkAttachmentType>().UpdateAsync(entityMapp);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<EditLK_AttachmentTypeResponse>.Success(
                    new EditLK_AttachmentTypeResponse(),
                    _sharedLocalizer["UpdateSuccessfully"]);
        }


    }

}

