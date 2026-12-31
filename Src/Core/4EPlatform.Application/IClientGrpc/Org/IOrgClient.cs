using ControlPanel.ORGHierararchy.Protos;

namespace _4EPlatform.Application.IClientGrpc.Org
{
    public interface IOrgClient
    {
        public Task<List<OrgDto>> GetOrgsByIds(List<string> OrgsIds);
        public Task<List<ResponseGetMembers>> GetOrgsByUserIds(List<string> userIds);

    }
}
