using _4EPlatform.Application.Features.SettingsFeatures.DefaultUsers.Query.GetAll;
using _4EPlatform.Application.Protos.DefaultUserProto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Services.DefaultUsers
{
    public class DefaultUserService : DefaultUserProtoService.DefaultUserProtoServiceBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public DefaultUserService(IUnitOfWork unitOfWork, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        public async override Task<ResponseGetAllDefaultUser> GetAllDefaultUser(RequestGetAllDefaultUser request, ServerCallContext context)
        {
            var response = new ResponseGetAllDefaultUser();
            var Dto = new GetAllDefaultUserRequest
            {
                TeamMemberType = (TeamMemberType)request.TeamMemberType,
                OrgType = (DefaultUserType?)request.OrgType,
                PageNumber = request.PageIndex,
                PageSize = request.PageSize
            };

            var DefualtUserData = await _mediator.Send(new GetAllDefaultUserQuery()
            {
                Request = Dto
            });

            response.DefaultUserRespones.AddRange(DefualtUserData.Value.DefaultUsers.Select(x => new DefaultUserProto
            {
                Id = x.Id.ToString(),
                UserId = x.UserId.ToString(),
                OrgType = (int)x.OrgType,
                TeamMemberType = (int)x.TeamMemberType,
                MemberWeight = (int)x.MemberWeight,
                UserfullName = x.UserfullName,
                UserImageUel = x.UserImageUel
            }));
        
            return response;
        }
    }
}
