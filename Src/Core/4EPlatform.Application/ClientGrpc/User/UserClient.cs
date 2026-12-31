using _4EPlatform.Application.Features.VacationsFeatures.Query.GetByUserId;
using _4EPlatform.Application.IClientGrpc.User;
using ControlPanel.UserManagement.Protos;
using ControlPanel.UserManagement.Protos.Bog;
using Microsoft.Extensions.Logging;

namespace _4EPlatform.Application.ClientGrpc.User
{

    public class UserClient : IUserClient
    {
        private readonly UserProtoService.UserProtoServiceClient _userProtoServiceClient;
        private readonly ILogger<UserClient> _logger;
        private readonly UsersServiceBogService.UsersServiceBogServiceClient _usersServiceBogServiceClient;
        private readonly UserFilterService.UserFilterServiceClient _userFilterServiceClient;


        public UserClient(UserProtoService.UserProtoServiceClient userProtoServiceClient,
            ILogger<UserClient> logger, UsersServiceBogService.UsersServiceBogServiceClient usersServiceBogServiceClient
, UserFilterService.UserFilterServiceClient userFilterServiceClient
            )
        {
            _userProtoServiceClient = userProtoServiceClient;
            _logger = logger;
            _usersServiceBogServiceClient = usersServiceBogServiceClient;
            _userFilterServiceClient = userFilterServiceClient;
        }
        public async Task<List<ResponseGetUserById>> GetUsersByIds(List<string> userIds)
        {
            try
            {
                if (userIds == null || !userIds.Any())
                {
                    return new List<ResponseGetUserById>();
                }
                var usersByIdsResponse = await _userProtoServiceClient.GetListOfUsersAsync(new RequestedUserList
                {
                    UserId = { userIds }
                });
                var userClientDtos = usersByIdsResponse.UserData.ToList() ?? new List<ResponseGetUserById>();

                return userClientDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new List<ResponseGetUserById>();

            }
        }

        public async Task<GetUsersResponse> GetUsersByIdsFilterAndPaginge(GetUsersRequest request)
        {
            try
            {

                var usersResponse = await _usersServiceBogServiceClient.GetUsersAsync(request);
                return usersResponse;
            }

            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new GetUsersResponse();

            }

        }


        public async Task<List<string>> GetAllUserIdsBySerach(string? userName)
        {
            try
            {
                if (string.IsNullOrEmpty(userName))
                    return new List<string>();

                var user = await _userProtoServiceClient.AllUsersPaginateAsync(new RequestUsersPaginate { PageNumber = 1, PageSize = 500000000, Search = userName });

                return user?.User?.Select(a => a.UserId
                     ).ToList() ?? new List<string>();
            }
            catch (Exception ex)
            {

                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new List<string>();
            }
        }

        public async Task<List<string>> GetAllUserIdsByRoleId(List<string> RolesIds)
        {
            try
            {
                if (RolesIds == null || !RolesIds.Any())
                {
                    return await Task.FromResult(new List<string>());
                }

                var userIdByRoleIdProto = await _userProtoServiceClient.GetUserIdByRoleIdAsync(new GetUserIdByRoleIdRequest
                {
                    RoleId = { RolesIds }
                });

                return userIdByRoleIdProto.UserIds.ToList() ?? new List<string>();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new List<string>();
            }

        }

        public async Task<UserDetails> GetUsersInfoByIds(string userId)
        {
            try
            {
                if (userId == null || !userId.Any())
                {
                    return new UserDetails();
                }

                var responseUserDataList = await _userProtoServiceClient.GetListOfUsersAsync(new RequestedUserList
                {
                    UserId = { userId }
                });
                var userData = responseUserDataList.UserData.FirstOrDefault(a => a.UserId.Equals(userId, StringComparison.OrdinalIgnoreCase));
                if (userData != null)
                {
                    var userDetails = new UserDetails
                    {
                        UserName = userData.UserName,
                        FirstName = userData.FirstName,
                        SecondName = userData.SecondName,
                        ThirdName = userData.ThirdName,
                        FourthName = userData.FourthName,
                        ImageUrl = userData.ImgUrl,
                        Email = userData.Email,
                        Address = userData.Address,
                        PhoneNumber = userData.PhoneNumber,
                        EmailAddress = userData.Email,
                        Roles = userData.Roles.ToList()
                    };

                    return userDetails;
                }
                return new UserDetails();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new UserDetails();
            }
        }



    }
}