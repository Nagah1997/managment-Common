using _4EPlatform.Application.Features.SettingsFeatures.LkIdentityType.Query.GetById;
using _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetAll;
using _4EPlatform.Domain.Models.LookUp;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKIdentityType.Query.GetById
{
    public class GetLKIdentityTypeByIdHandler
        : IRequestHandler<GetLKIdentityTypeByIdQuery, Result<GetLkIdentityTypeByIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetLKIdentityTypeByIdHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Handles retrieving a single LKIdentityType record by its unique identifier.
        /// Returns NotFound if the record does not exist or has been deleted.
        /// </summary>
        /// <param name="request">The query containing the Id of the LKIdentityType to retrieve.</param>
        /// <param name="cancellationToken">Token to cancel the async operation if needed.</param>
        /// <returns>
        /// Returns <see cref="Result{GetLkIdentityTypeByIdResponse}"/> with the record on success,
        /// or an error message if the record was not found.
        /// </returns>
        public async Task<Result<GetLkIdentityTypeByIdResponse>> Handle(
            GetLKIdentityTypeByIdQuery request,
            CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork
                .Repository<Domain.Models.LookUp.LKIdentityType>()
                .GetAllAsNoTracking(x => x.Id == request.Id && x.State != State.Deleted)
                .Select(x => new GetLkIdentityTypeByIdResponse()
                
                    {
                        Id = x.Id,
                        NameAr = x.NameAr,
                        NameEn = x.NameEn,
                        IsSeed = x.IsSeed
                    })
                .FirstOrDefaultAsync();

            if (entity == null)
            {
                return Result<GetLkIdentityTypeByIdResponse>.Error(
                    _sharedLocalizer["NotFound"]);
            }

            return Result<GetLkIdentityTypeByIdResponse>.Success(

                entity,

               _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}