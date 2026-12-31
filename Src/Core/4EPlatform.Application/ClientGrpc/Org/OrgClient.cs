using _4EPlatform.Application.IClientGrpc.Org;
using ControlPanel.ORGHierararchy.Protos;
using Microsoft.Extensions.Logging;

namespace _4EPlatform.Application.ClientGrpc.Org
{
    public class OrgClient : IOrgClient
    {
        private readonly ILogger<OrgClient> _logger;
        private readonly OrgProtoService.OrgProtoServiceClient _orgClient;
        private readonly OrgMembersProtoService.OrgMembersProtoServiceClient _orgMembersClient;
        public OrgClient(ILogger<OrgClient> logger , OrgProtoService.OrgProtoServiceClient orgClient, OrgMembersProtoService.OrgMembersProtoServiceClient orgMembersClient)
        {
            _logger = logger;
            _orgClient = orgClient;
            _orgMembersClient = orgMembersClient;
        }

        public async Task<List<OrgDto>> GetOrgsByIds(List<string> OrgsIds)
        {
            try
            {

                if (OrgsIds == null || OrgsIds.Count == 0)
                {
                    return new List<OrgDto>();
                }
                var orgsByIdsResponse = await _orgClient.GetOrgHierarchysByIdsAsync(new GetOrgHierarchysByIdsRequest
                {
                    OrgId = { OrgsIds }
                });
                var orgClientDtos = orgsByIdsResponse.Orgs.ToList() ?? new List<OrgDto>();
                return orgClientDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");

                return new List<OrgDto>();
                    
                    }
        }
        public async Task<List<ResponseGetMembers>> GetOrgsByUserIds(List<string> userIds)
        {
            try
            {

                if (userIds == null || userIds.Count == 0)
                {
                    return new List<ResponseGetMembers>();
                }
                var orgsByIdsResponse = await _orgMembersClient.GetOrgForMembersAsync(new RequestGetOrgForMembers
                {
                    UserId = { userIds }
                });
                var orgClientDtos = orgsByIdsResponse.ResponseALLManger.ToList() ?? new List<ResponseGetMembers>();
                return orgClientDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");

                return new List<ResponseGetMembers>();

            }
        }

    }

}
