using _4EPlatform.Application.Proto.RelatedLKSecretLevelForDefensesProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForDocumentArchiveProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForSharesProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForStudyProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForTasksProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForUserMangmentProto;

namespace _4EPlatform.Application.IClientGrpc.RelatedLKSecretLevel
{
    public interface IRelatedLKSecretLevel
    {
        public List<ResponseGetAllRelatedLKSecretLevelForStudyProto> GetAllRelatedLKSecretLevelForStudy(List<string> Ids);
        public List<ResponseGetAllRelatedLKSecretLevelForDefensesProto> GetAllRelatedLKSecretLevelForDefenses(List<string> Ids);

        public List<ResponseGetAllRelatedLKSecretLevelForDocumentArchiveProto> GetAllRelatedLKSecretLevelForDocumentArchive(List<string> Ids);

        public List<ResponseGetAllRelatedLKSecretLevelForTasksProto> GetAllRelatedLKSecretLevelForTasks(List<string> Ids);

        public List<ResponseGetAllRelatedLKSecretLevelForSharesProto> GetAllRelatedLKSecretLevelForShares(List<string> Ids);
        public List<ResponseGetAllRelatedLKSecretLevelForUserMangmentProto> GetAllRelatedLKSecretLevelForUserMangment(List<string> Ids);

    }
}
