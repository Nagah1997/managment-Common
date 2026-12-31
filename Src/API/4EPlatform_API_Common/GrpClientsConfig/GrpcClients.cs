using _4EPlatform.Application.Proto.RelatedLKSecretLevelForDefensesProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForDocumentArchiveProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForSharesProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForStudyProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForTasksProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForUserMangmentProto;
using _4EPlatform.Application.Protos.JudgmentPermission;
using ControlPanel.ORGHierararchy.Protos;
using ControlPanel.UserManagement.Protos;
using ControlPanel.UserManagement.Protos.Bog;
using Notification.Aggregator.Protos;

namespace _4EPlatform_Common_API.GrpClientsConfig
{
    public static class GrpcClients
    {


        public static void AddUserManagementGrpcClients(
            this IServiceCollection services,
            string UserManagmentUrl)
        {
            services.AddGrpcServiceClient<PermissionGroupingService.PermissionGroupingServiceClient>(UserManagmentUrl);
            services.AddGrpcServiceClient<UserProtoService.UserProtoServiceClient>(UserManagmentUrl);
            services.AddGrpcServiceClient<UserFilterService.UserFilterServiceClient>(UserManagmentUrl);
            services.AddGrpcServiceClient<UsersServiceBogService.UsersServiceBogServiceClient>(UserManagmentUrl);
            services.AddGrpcServiceClient<RelatedLKSecretLevelForUserMangmentProtoService.RelatedLKSecretLevelForUserMangmentProtoServiceClient>(UserManagmentUrl);

        }
        public static void AddStudyGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<StudyPermissionProtoServies.StudyPermissionProtoServiesClient>(url);
            services.AddGrpcServiceClient<RelatedLKSecretLevelForStudyProtoService.RelatedLKSecretLevelForStudyProtoServiceClient>(url);
        }

        public static void AddDefenseGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<RelatedLKSecretLevelForDefensesProtoService.RelatedLKSecretLevelForDefensesProtoServiceClient>(url);
        }

        public static void AddArchiveDocumentGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<RelatedLKSecretLevelForDocumentArchiveProtoService.RelatedLKSecretLevelForDocumentArchiveProtoServiceClient>(url);
        }
        public static void AddSharesGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<RelatedLKSecretLevelForSharesProtoService.RelatedLKSecretLevelForSharesProtoServiceClient>(url);
        }
        public static void AddTasksGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<RelatedLKSecretLevelForTasksProtoService.RelatedLKSecretLevelForTasksProtoServiceClient>(url);
        }

        public static void AddLegalGrpcClients(
   this IServiceCollection services,
   string LegalManagmentUrl)
        {
            services.AddGrpcServiceClient<LegalPermissionProtoService.LegalPermissionProtoServiceClient>(LegalManagmentUrl);
        }
        public static void AddBlogGrpcClients(
           this IServiceCollection services,
           string BlogManagmentUrl)
        {
            services.AddGrpcServiceClient<JudgmentPermissionProtoService.JudgmentPermissionProtoServiceClient>(BlogManagmentUrl);
        }


        public static void AddOrgHierararchyGrpcClients(
          this IServiceCollection services,
          string orgHierararchyUrl)
        {
            services.AddGrpcServiceClient<OrgProtoService.OrgProtoServiceClient>(orgHierararchyUrl);
            services.AddGrpcServiceClient<OrgMembersProtoService.OrgMembersProtoServiceClient>(orgHierararchyUrl);

        }

        public static void AddNotificationClient(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<ReceivedNotificationServices.ReceivedNotificationServicesClient>(url);

        }

    }
}
