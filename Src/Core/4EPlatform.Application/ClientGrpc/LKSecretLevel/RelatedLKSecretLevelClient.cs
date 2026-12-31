using _4EPlatform.Application.IClientGrpc.RelatedLKSecretLevel;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForDefensesProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForDocumentArchiveProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForSharesProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForStudyProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForTasksProto;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForUserMangmentProto;

using Microsoft.Extensions.Logging;

namespace _4EPlatform.Application.ClientGrpc.LKSecretLevel
{
    public class RelatedLKSecretLevelClient : IRelatedLKSecretLevel
    {
        private readonly RelatedLKSecretLevelForDefensesProtoService.RelatedLKSecretLevelForDefensesProtoServiceClient _relatedLKSecretLevelForDefensesProtoServiceClient;
        private readonly RelatedLKSecretLevelForDocumentArchiveProtoService.RelatedLKSecretLevelForDocumentArchiveProtoServiceClient _relatedLKSecretLevelForDocumentArchiveProtoServiceClient;
        private readonly RelatedLKSecretLevelForUserMangmentProtoService.RelatedLKSecretLevelForUserMangmentProtoServiceClient _relatedLKSecretLevelForUserMangmentProtoServiceClient;
        private readonly RelatedLKSecretLevelForSharesProtoService.RelatedLKSecretLevelForSharesProtoServiceClient _relatedLKSecretLevelForSharesProtoServiceClient;
        private readonly RelatedLKSecretLevelForStudyProtoService.RelatedLKSecretLevelForStudyProtoServiceClient _relatedLKSecretLevelForStudyProtoServiceClient;
        private readonly RelatedLKSecretLevelForTasksProtoService.RelatedLKSecretLevelForTasksProtoServiceClient _relatedLKSecretLevelForTasksProtoServiceClient;
        private readonly ILogger<RelatedLKSecretLevelClient> _logger;

        public RelatedLKSecretLevelClient(ILogger<RelatedLKSecretLevelClient> logger, RelatedLKSecretLevelForDefensesProtoService.RelatedLKSecretLevelForDefensesProtoServiceClient relatedLKSecretLevelForDefensesProtoServiceClient, RelatedLKSecretLevelForDocumentArchiveProtoService.RelatedLKSecretLevelForDocumentArchiveProtoServiceClient relatedLKSecretLevelForDocumentArchiveProtoServiceClient, RelatedLKSecretLevelForUserMangmentProtoService.RelatedLKSecretLevelForUserMangmentProtoServiceClient relatedLKSecretLevelForUserMangmentProtoServiceClient, RelatedLKSecretLevelForSharesProtoService.RelatedLKSecretLevelForSharesProtoServiceClient relatedLKSecretLevelForSharesProtoServiceClient, RelatedLKSecretLevelForStudyProtoService.RelatedLKSecretLevelForStudyProtoServiceClient relatedLKSecretLevelForStudyProtoServiceClient, RelatedLKSecretLevelForTasksProtoService.RelatedLKSecretLevelForTasksProtoServiceClient relatedLKSecretLevelForTasksProtoServiceClient)
        {
            _logger = logger;
            _relatedLKSecretLevelForDefensesProtoServiceClient = relatedLKSecretLevelForDefensesProtoServiceClient;
            _relatedLKSecretLevelForDocumentArchiveProtoServiceClient = relatedLKSecretLevelForDocumentArchiveProtoServiceClient;
            _relatedLKSecretLevelForUserMangmentProtoServiceClient = relatedLKSecretLevelForUserMangmentProtoServiceClient;
            _relatedLKSecretLevelForSharesProtoServiceClient = relatedLKSecretLevelForSharesProtoServiceClient;
            _relatedLKSecretLevelForStudyProtoServiceClient = relatedLKSecretLevelForStudyProtoServiceClient;
            _relatedLKSecretLevelForTasksProtoServiceClient = relatedLKSecretLevelForTasksProtoServiceClient;
        }

        public List<ResponseGetAllRelatedLKSecretLevelForDefensesProto> GetAllRelatedLKSecretLevelForDefenses(List<string> Ids)
        {
            try
            {
                var protoResponse = new ResponseGetAllRelatedLKSecretLevelForDefenses();

                var protoRequest = Ids.Select(x => new RequestGetAllRelatedLKSecretLevelForDefensesProto
                {
                    LKSecretLevelId = x

                }).ToList();

                var protoquery = new RequestGetAllRelatedLKSecretLevelForDefenses();
                protoquery.LKSecretLevelRequest.AddRange(protoRequest);
                protoResponse = _relatedLKSecretLevelForDefensesProtoServiceClient.GetAllRelatedLKSecretLevelForDefenses(protoquery);
                return protoResponse.LKSecretLevelsData.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                throw;
            }
        }

        public List<ResponseGetAllRelatedLKSecretLevelForDocumentArchiveProto> GetAllRelatedLKSecretLevelForDocumentArchive(List<string> Ids)
        {
            try
            {
                var protoResponse = new ResponseGetAllRelatedLKSecretLevelForDocumentArchive();
                var protoRequest = Ids.Select(x => new RequestGetAllRelatedLKSecretLevelForDocumentArchiveProto
                {
                    LKSecretLevelId = x
                }).ToList();
                var protoquery = new RequestGetAllRelatedLKSecretLevelForDocumentArchive();
                protoquery.LKSecretLevelRequest.AddRange(protoRequest);
                protoResponse = _relatedLKSecretLevelForDocumentArchiveProtoServiceClient.GetAllRelatedLKSecretLevelForDocumentArchive(protoquery);
                return protoResponse.LKSecretLevelsData.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                throw;
            }

        }

        public List<ResponseGetAllRelatedLKSecretLevelForSharesProto> GetAllRelatedLKSecretLevelForShares(List<string> Ids)
        {
            try
            {
                var protoResponse = new ResponseGetAllRelatedLKSecretLevelForShares();

                var protoRequest = Ids.Select(x => new RequestGetAllRelatedLKSecretLevelForSharesProto
                {
                    LKSecretLevelId = x

                }).ToList();

                var protoquery = new RequestGetAllRelatedLKSecretLevelForShares();
                protoquery.LKSecretLevelRequest.AddRange(protoRequest);
                protoResponse = _relatedLKSecretLevelForSharesProtoServiceClient.GetAllRelatedLKSecretLevelForShares(protoquery);
                return protoResponse.LKSecretLevelsData.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                throw;
            }
        }

        public List<ResponseGetAllRelatedLKSecretLevelForStudyProto> GetAllRelatedLKSecretLevelForStudy(List<string> Ids)
        {
            try
            {
                var protoResponse = new ResponseGetAllRelatedLKSecretLevelForStudy();

                var protoRequest = Ids.Select(x => new RequestGetAllRelatedLKSecretLevelForStudyProto
                {
                    LKSecretLevelId = x

                }).ToList();

                var protoquery = new RequestGetAllRelatedLKSecretLevelForStudy();
                protoquery.LKSecretLevelRequest.AddRange(protoRequest);
                protoResponse = _relatedLKSecretLevelForStudyProtoServiceClient.GetAllRelatedLKSecretLevelForStudy(protoquery);
                return protoResponse.LKSecretLevelsData.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                throw;
            }
        }

        public List<ResponseGetAllRelatedLKSecretLevelForTasksProto> GetAllRelatedLKSecretLevelForTasks(List<string> Ids)
        {
            try
            {
                var protoResponse = new ResponseGetAllRelatedLKSecretLevelForTasks();

                var protoRequest = Ids.Select(x => new RequestGetAllRelatedLKSecretLevelForTasksProto
                {
                    LKSecretLevelId = x

                }).ToList();

                var protoquery = new RequestGetAllRelatedLKSecretLevelForTasks();
                protoquery.LKSecretLevelRequest.AddRange(protoRequest);
                protoResponse = _relatedLKSecretLevelForTasksProtoServiceClient.GetAllRelatedLKSecretLevelForTasks(protoquery);
                return protoResponse.LKSecretLevelsData.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                throw;
            }
        }

        public List<ResponseGetAllRelatedLKSecretLevelForUserMangmentProto> GetAllRelatedLKSecretLevelForUserMangment(List<string> Ids)
        {
            try
            {
                var protoResponse = new ResponseGetAllRelatedLKSecretLevelForUserMangment();
                var protoRequest = Ids.Select(x => new RequestGetAllRelatedLKSecretLevelForUserMangmentProto
                {
                    LKSecretLevelId = x
                }).ToList();
                var protoquery = new RequestGetAllRelatedLKSecretLevelForUserMangment();
                protoquery.LKSecretLevelRequest.AddRange(protoRequest);
                protoResponse = _relatedLKSecretLevelForUserMangmentProtoServiceClient.GetAllRelatedLKSecretLevelForUserMangment(protoquery);
                return protoResponse.LKSecretLevelsData.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                throw;
            }
        }
    }
}
