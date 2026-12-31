using _4EPlatform.Application.Features.VacationsFeatures.Query.GetByUserId;
using ControlPanel.UserManagement.Protos;
using ControlPanel.UserManagement.Protos.Bog;

namespace _4EPlatform.Application.IClientGrpc.User
{
    public interface IUserClient
    {
        public Task<List<ResponseGetUserById>> GetUsersByIds(List<string> userIds);
        Task<List<string>> GetAllUserIdsBySerach(string? userName);
        Task<List<string>> GetAllUserIdsByRoleId(List<string> RolesIds);
        Task<UserDetails> GetUsersInfoByIds(string userId);

        Task<GetUsersResponse> GetUsersByIdsFilterAndPaginge(GetUsersRequest request);
    }
}
