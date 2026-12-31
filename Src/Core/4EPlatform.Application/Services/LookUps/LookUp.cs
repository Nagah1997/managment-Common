using _4EPlatform.Application.LookupsProto.Protos;
using _4EPlatform.Application.Services.LookUps.DTO;


namespace _4EPlatform.Application.Services.LookUps
{
    public class LookUp(IUnitOfWork _unitOfWork) : LookUpsService.LookUpsServiceBase
    {

        public async override Task<ResponseGetAllLookUps> GetAllLookups(RequestedLookUpsLists request, ServerCallContext context)
        {

            var response = new ResponseGetAllLookUps();

            if (request.LKSecretLevellId.Count() > 0)
            {
                List<Guid> LKSecretLevellIds = request.LKSecretLevellId
                    .Where(id => Guid.TryParse(id, out _))
                    .Select(Guid.Parse)
                    .ToList();
                var lKSecretLevel = await _unitOfWork.Repository<LKSecretLevel>().GetAllAsNoTracking(x => x.State == State.NotDeleted && LKSecretLevellIds.Contains(x.Id))
                            .Select(x => new LookSecretLevelDTO
                            {
                                Id = x.Id,
                                NameAr = x.NameAr,
                                NameEn = x.NameEn,
                                Index = x.Weight,
                                IsSeed = x.IsSeed,
                            })
              .ToListAsync();


                var grpcResponseList = lKSecretLevel.Select(x => new ResponseGetLookUpSecertLevelById
                {
                    Id = x.Id.ToString(),
                    NameAr = x.NameAr ?? string.Empty,
                    NameEn = x.NameEn ?? string.Empty,
                    Index = x.Index,
                    IsSeed = x.IsSeed
                }).ToList();

                response.SecertLevelData.Add(grpcResponseList);
            }
            if (request.LKStudyDirctionId.Count() > 0)
            {
                List<Guid> LKStudyDirctionIds = request.LKStudyDirctionId
                              .Where(id => Guid.TryParse(id, out _))
                              .Select(Guid.Parse)
                              .ToList();

                var lKStudyDirection = await _unitOfWork.Repository<LKStudyDirection>().GetAllAsNoTracking(x => x.State == State.NotDeleted && LKStudyDirctionIds.Contains(x.Id))
                                  .Select(x => new LookDTO
                                  {
                                      Id = x.Id,
                                      NameAr = x.NameAr,
                                      NameEn = x.NameEn,

                                  })


                    .ToListAsync();
                var grpcResponseList = lKStudyDirection.Select(x => new ResponseGetLookUpById
                {
                    Id = x.Id.ToString(),
                    NameAr = x.NameAr ?? string.Empty,
                    NameEn = x.NameEn ?? string.Empty,
                    IsSeed = x.IsSeed
                }).ToList();
                response.LKStudyDirctionData.Add(grpcResponseList);
            }
            if (request.LKTransactionTypeId.Count() > 0)
            {

                List<Guid> LKTransactionLevelIds = request.LKTransactionLevelId
                          .Where(id => Guid.TryParse(id, out _))
                          .Select(Guid.Parse)
                          .ToList();

                var lKTransactionType = await _unitOfWork.Repository<LKTransactionType>().GetAllAsNoTracking(x => x.State == State.NotDeleted && LKTransactionLevelIds.Contains(x.Id))
                                  .Select(x => new LookDTO
                                  {
                                      Id = x.Id,
                                      NameAr = x.NameAr,
                                      NameEn = x.NameEn,

                                  })
                .ToListAsync();

                var grpcResponseList = lKTransactionType.Select(x => new ResponseGetLookUpById
                {
                    Id = x.Id.ToString(),
                    NameAr = x.NameAr ?? string.Empty,
                    NameEn = x.NameEn ?? string.Empty,
                    IsSeed = x.IsSeed
                }).ToList();
                response.LKTransactionTypeData.Add(grpcResponseList);

            }
            if (request.LKTransactionLevelId.Count() > 0)
            {

                List<Guid> LKTransactionLevelIds = request.LKTransactionLevelId
                        .Where(id => Guid.TryParse(id, out _))
                        .Select(Guid.Parse)
                        .ToList();

                var lKTransaction = await _unitOfWork.Repository<LKTransactionLevel>().GetAllAsNoTracking(x => x.State == State.NotDeleted && LKTransactionLevelIds.Contains(x.Id))
                                  .Select(x => new LookDTO
                                  {
                                      Id = x.Id,
                                      NameAr = x.NameAr,
                                      NameEn = x.NameEn,
                                      IsSeed = x.IsSeed,
                                  })


                    .ToListAsync();



                var grpcResponseList = lKTransaction.Select(x => new ResponseGetLookUpTransctionLevelById
                {
                    Id = x.Id.ToString(),
                    NameAr = x.NameAr ?? string.Empty,
                    NameEn = x.NameEn ?? string.Empty,
                    IsSeed = x.IsSeed
                }).ToList();
                response.LKTransactionLevel.Add(grpcResponseList);
            }
            if (request.LKProjectId.Count() > 0)
            {

                List<Guid> LKProjectIds = request.LKProjectId
                        .Where(id => Guid.TryParse(id, out _))
                        .Select(Guid.Parse)
                        .ToList();


                var lookUp = await _unitOfWork.Repository<LKProject>().GetAllAsNoTracking(x => x.State == State.NotDeleted && LKProjectIds.Contains(x.Id))
                                  .Select(x => new LookProjectDTO
                                  {
                                      Id = x.Id,
                                      TitleAr = x.TitleAr,
                                      TitleEn = x.TitleEn,
                                      DescriptionAr = x.DesciptionAr ?? "",
                                      DescriptionEn = x.DesciptionEn ?? "",

                                  })


                    .ToListAsync();



                var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpProjectById
                {
                    Id = x.Id.ToString(),
                    TitleAr = x.TitleAr ?? string.Empty,
                    TitleEn = x.TitleEn ?? string.Empty,
                    DescriptionAr = x.DescriptionAr ?? string.Empty,
                    DescriptionEn = x.DescriptionEn ?? string.Empty,

                }).ToList();



                response.ProjectData.Add(grpcResponseList);
            }
            if (request.LKattachmentTypeId.Count() > 0)
            {

                List<Guid> LKAttachmentTypeIds = request.LKattachmentTypeId
                        .Where(id => Guid.TryParse(id, out _))
                        .Select(Guid.Parse)
                        .ToList();

                var LKAttachmentType = await _unitOfWork.Repository<LkAttachmentType>().GetAllAsNoTracking(x => x.State == State.NotDeleted && LKAttachmentTypeIds.Contains(x.Id))
                                  .Select(x => new LookDTO
                                  {
                                      Id = x.Id,
                                      NameAr = x.NameAr,
                                      NameEn = x.NameEn,
                                      IsSeed = x.IsSeed,
                                  })


                    .ToListAsync();



                var grpcResponseList = LKAttachmentType.Select(x => new ResponseGetLookUpById
                {
                    Id = x.Id.ToString(),
                    NameAr = x.NameAr ?? string.Empty,
                    NameEn = x.NameEn ?? string.Empty,
                    IsSeed = x.IsSeed
                }).ToList();
                response.AttachmentTypeData.Add(grpcResponseList);
            }
            if (request.LKStudyFilterColumnTypeId.Count() > 0)
            {

                List<Guid> lKStudyFilterColumnsType = request.LKStudyFilterColumnTypeId
                        .Where(id => Guid.TryParse(id, out _))
                        .Select(Guid.Parse)
                        .ToList();

                var lkStudyFilterColumns = await _unitOfWork.Repository<Domain.Models.LookUp.LKStudyFilterColumn>()
                    .GetAllAsNoTracking(x => x.State == State.NotDeleted && lKStudyFilterColumnsType.Contains(x.Id))
                                  .Select(x => new LookDTO
                                  {
                                      Id = x.Id,
                                      NameAr = x.NameAr,
                                      NameEn = x.NameEn,
                                      IsSeed = x.IsSeed,
                                  })


                    .ToListAsync();



                var grpcResponseList = lkStudyFilterColumns.Select(x => new ResponseGetLookUpById
                {
                    Id = x.Id.ToString(),
                    NameAr = x.NameAr ?? string.Empty,
                    NameEn = x.NameEn ?? string.Empty,
                    IsSeed = x.IsSeed
                }).ToList();
                response.LKStudyFilterColumnTypeData.Add(grpcResponseList);
            }


            return await Task.FromResult(response);
        }
        public async override Task<ResponseLookUpSecertLevelList> GetAllSecretLevel(RequestedLookUpAll request, ServerCallContext context)
        {



            var lookUp = await _unitOfWork.Repository<LKSecretLevel>().GetAllAsNoTracking(x => x.State == State.NotDeleted)
                              .Select(x => new LookSecretLevelDTO
                              {
                                  Id = x.Id,
                                  NameAr = x.NameAr,
                                  NameEn = x.NameEn,
                                  Index = x.Weight,
                                  IsSeed = x.IsSeed,
                              })


                .ToListAsync();

            var response = new ResponseLookUpSecertLevelList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpSecertLevelById
            {
                Id = x.Id.ToString(),
                NameAr = x.NameAr ?? string.Empty,
                NameEn = x.NameEn ?? string.Empty,
                Index = x.Index,
                IsSeed = x.IsSeed
            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }
        public async override Task<ResponseLookUpIdentityTypeList> GetAllIdentityType(RequestedLookUpAll request, ServerCallContext context)
        {



            var lookUp = await _unitOfWork.Repository<LKIdentityType>().GetAllAsNoTracking(x => x.State == State.NotDeleted)
                              .Select(x => new LookSecretLevelDTO
                              {
                                  Id = x.Id,
                                  NameAr = x.NameAr,
                                  NameEn = x.NameEn,
                                  IsSeed = x.IsSeed,
                              })


                .ToListAsync();

            var response = new ResponseLookUpIdentityTypeList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpById
            {
                Id = x.Id.ToString(),
                NameAr = x.NameAr ?? string.Empty,
                NameEn = x.NameEn ?? string.Empty,
 
                IsSeed = x.IsSeed
            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }
        public async override Task<ResponseLookUpSecertLevelList> GetListOfSecretLevel(RequestedLookUpList request, ServerCallContext context)
        {


            List<Guid> userGuids = request.LookUpId
                          .Where(id => Guid.TryParse(id, out _))
                          .Select(Guid.Parse)
                          .ToList();

            var lookUp = await _unitOfWork.Repository<LKSecretLevel>().GetAllAsNoTracking(x => x.State == State.NotDeleted && userGuids.Contains(x.Id))
                              .Select(x => new LookSecretLevelDTO
                              {
                                  Id = x.Id,
                                  NameAr = x.NameAr,
                                  NameEn = x.NameEn,
                                  Index = x.Weight,
                                  IsSeed = x.IsSeed,
                              })


                .ToListAsync();

            var response = new ResponseLookUpSecertLevelList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpSecertLevelById
            {
                Id = x.Id.ToString(),
                NameAr = x.NameAr ?? string.Empty,
                NameEn = x.NameEn ?? string.Empty,
                Index = x.Index,
                IsSeed = x.IsSeed
            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }

        public async override Task<ResponseLookUpList> GetListOfLkUpdateDocumentRequests(RequestedLookUpList request, ServerCallContext context)
        {


            List<Guid> userGuids = request.LookUpId
                          .Where(id => Guid.TryParse(id, out _))
                          .Select(Guid.Parse)
                          .ToList();

            var lookUp = await _unitOfWork.Repository<LkUpdateDocumentRequest>().GetAllAsNoTracking(x => x.State == State.NotDeleted && userGuids.Contains(x.Id))
                              .Select(x => new LookDTO
                              {
                                  Id = x.Id,
                                  NameAr = x.NameAr,
                                  NameEn = x.NameEn,

                              })


                .ToListAsync();

            var response = new ResponseLookUpList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpById
            {
                Id = x.Id.ToString(),
                NameAr = x.NameAr ?? string.Empty,
                NameEn = x.NameEn ?? string.Empty,
                IsSeed = x.IsSeed
            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }

        public async override Task<ResponseLookUpList> GetListOfLKTransactionLevel(RequestedLookUpList request, ServerCallContext context)
        {


            List<Guid> userGuids = request.LookUpId
                          .Where(id => Guid.TryParse(id, out _))
                          .Select(Guid.Parse)
                          .ToList();

            var lookUp = await _unitOfWork.Repository<LKTransactionLevel>().GetAllAsNoTracking(x => x.State == State.NotDeleted && userGuids.Contains(x.Id))
                              .Select(x => new LookDTO
                              {
                                  Id = x.Id,
                                  NameAr = x.NameAr,
                                  NameEn = x.NameEn,
                                  IsSeed = x.IsSeed,
                              })


                .ToListAsync();

            var response = new ResponseLookUpList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpById
            {
                Id = x.Id.ToString(),
                NameAr = x.NameAr ?? string.Empty,
                NameEn = x.NameEn ?? string.Empty,
                IsSeed = x.IsSeed
            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }


        public async override Task<ResponseLookUpList> GetListOfLKTransactionType(RequestedLookUpList request, ServerCallContext context)
        {


            List<Guid> userGuids = request.LookUpId
                          .Where(id => Guid.TryParse(id, out _))
                          .Select(Guid.Parse)
                          .ToList();

            var lookUp = await _unitOfWork.Repository<LKTransactionType>().GetAllAsNoTracking(x => x.State == State.NotDeleted && userGuids.Contains(x.Id))
                              .Select(x => new LookDTO
                              {
                                  Id = x.Id,
                                  NameAr = x.NameAr,
                                  NameEn = x.NameEn,

                              })


                .ToListAsync();

            var response = new ResponseLookUpList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpById
            {
                Id = x.Id.ToString(),
                NameAr = x.NameAr ?? string.Empty,
                NameEn = x.NameEn ?? string.Empty,
                IsSeed = x.IsSeed
            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }


        public async override Task<ResponseLookUpList> GetListTeamMemberType(RequestedLookUpList request, ServerCallContext context)
        {


            List<Guid> userGuids = request.LookUpId
                          .Where(id => Guid.TryParse(id, out _))
                          .Select(Guid.Parse)
                          .ToList();

            var lookUp = await _unitOfWork.Repository<Domain.Models.LookUp.LKTeamMemberType>().GetAllAsNoTracking(x => x.State == State.NotDeleted && userGuids.Contains(x.Id))
                              .Select(x => new LookDTO
                              {
                                  Id = x.Id,
                                  NameAr = x.NameAr,
                                  NameEn = x.NameEn,
                                  IsSeed = x.IsSeed,
                              })


                .ToListAsync();

            var response = new ResponseLookUpList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpById
            {
                Id = x.Id.ToString(),
                NameAr = x.NameAr ?? string.Empty,
                NameEn = x.NameEn ?? string.Empty,
                IsSeed = x.IsSeed
            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }
        public async override Task<ResponseLookUpList> GetListOfOpeningKey(RequestedLookUpList request, ServerCallContext context)
        {


            List<Guid> userGuids = request.LookUpId
                          .Where(id => Guid.TryParse(id, out _))
                          .Select(Guid.Parse)
                          .ToList();

            var lookUp = await _unitOfWork.Repository<OpeningKey>().GetAllAsNoTracking(x => x.State == State.NotDeleted && userGuids.Contains(x.Id))
                              .Select(x => new LookDTO
                              {
                                  Id = x.Id,
                                  NameAr = x.Name,

                              })


                .ToListAsync();

            var response = new ResponseLookUpList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpById
            {
                Id = x.Id.ToString(),
                NameAr = x.NameAr ?? string.Empty,
                NameEn = x.NameEn ?? string.Empty,
                IsSeed = x.IsSeed
            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }
        public async override Task<ResponseLookUpList> GetListOfLKStudyDirction(RequestedLookUpList request, ServerCallContext context)
        {


            List<Guid> userGuids = request.LookUpId
                          .Where(id => Guid.TryParse(id, out _))
                          .Select(Guid.Parse)
                          .ToList();

            var lookUp = await _unitOfWork.Repository<LKStudyDirection>().GetAllAsNoTracking(x => x.State == State.NotDeleted && userGuids.Contains(x.Id))
                              .Select(x => new LookDTO
                              {
                                  Id = x.Id,
                                  NameAr = x.NameAr,
                                  NameEn = x.NameEn,

                              })


                .ToListAsync();

            var response = new ResponseLookUpList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpById
            {
                Id = x.Id.ToString(),
                NameAr = x.NameAr ?? string.Empty,
                NameEn = x.NameEn ?? string.Empty,
                IsSeed = x.IsSeed
            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }
        public async override Task<ResponseProjectList> GetListOfLKProject(RequestedLookUpList request, ServerCallContext context)
        {


            List<Guid> userGuids = request.LookUpId
                          .Where(id => Guid.TryParse(id, out _))
                          .Select(Guid.Parse)
                          .ToList();

            var lookUp = await _unitOfWork.Repository<LKProject>().GetAllAsNoTracking(x => x.State == State.NotDeleted && userGuids.Contains(x.Id))
                              .Select(x => new LookProjectDTO
                              {
                                  Id = x.Id,
                                  TitleAr = x.TitleAr,
                                  TitleEn = x.TitleEn,
                                  DescriptionAr = x.DesciptionAr ?? "",
                                  DescriptionEn = x.DesciptionEn ?? "",

                              })


                .ToListAsync();

            var response = new ResponseProjectList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpProjectById
            {
                Id = x.Id.ToString(),
                TitleAr = x.TitleAr ?? string.Empty,
                TitleEn = x.TitleEn ?? string.Empty,
                DescriptionAr = x.DescriptionAr ?? string.Empty,
                DescriptionEn = x.DescriptionEn ?? string.Empty,

            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }

        public override async Task<ResponseLookUpList> GetListLkAttachmentType(RequestedLookUpList request, ServerCallContext context)
        {
            List<Guid> userGuids = request.LookUpId
                          .Where(id => Guid.TryParse(id, out _))
                          .Select(Guid.Parse)
                          .ToList();

            var lookUp = await _unitOfWork.Repository<LkAttachmentType>().
                GetAllAsNoTracking(x => x.State == State.NotDeleted && userGuids.Contains(x.Id))
                              .Select(x => new LookDTO
                              {
                                  Id = x.Id,
                                  NameAr = x.NameAr,
                                  NameEn = x.NameEn,
                                  IsSeed = x.IsSeed,
                              }).ToListAsync();

            var response = new ResponseLookUpList();

            var grpcResponseList = lookUp.Select(x => new ResponseGetLookUpById
            {
                Id = x.Id.ToString(),
                NameAr = x.NameAr ?? string.Empty,
                NameEn = x.NameEn ?? string.Empty,
                IsSeed = x.IsSeed
            }).ToList();
            response.LookUpData.Add(grpcResponseList);

            return await Task.FromResult(response);
        }

        public override async Task<ResponseGetDefaultUser> GetDefaultUser(RequestedGetDefaultUser request, ServerCallContext context)
        {

            var defaultUser = await _unitOfWork.Repository<DefaultUser>().
                GetAllAsNoTracking(x => x.State == State.NotDeleted && x.OrgType == (DefaultUserType)request.OrgType && x.TeamMemberType == (TeamMemberType)request.TeamMemberType)
                              .Select(x => new ResponseGetDefaultUser
                              {
                                  UserId = x.UserId.ToString()
                              }).FirstOrDefaultAsync();


            return defaultUser;
        }


        public async override Task<ResponseCheckWeightLkSecret> CheckWeightLkSecret(RequestCheckWeightLkSecret request, ServerCallContext context)
        {


            Guid MainWeightId = Guid.TryParse(request.MainWeightId, out var mainWeight) ? mainWeight : Guid.Empty;
            Guid SubWeightId = Guid.TryParse(request.SubWeightId, out var subWeight) ? subWeight : Guid.Empty;
            var query = _unitOfWork.Repository<LKSecretLevel>().GetAllAsNoTracking(x => x.Id == MainWeightId || x.Id == SubWeightId);


            bool result = await query.GroupBy(x => 1)
            .Select(g =>
                    g.Where(x => x.Id == SubWeightId).Select(x => x.Weight).FirstOrDefault()
                   >=
                    g.Where(x => x.Id == MainWeightId).Select(x => x.Weight).FirstOrDefault()
                    ).FirstOrDefaultAsync();

            var response = new ResponseCheckWeightLkSecret();
            try
            {
                response.IsSuccess = true;
                response.Value = result;
                response.Message = "Success";

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"Error:{ex.Message}";
            }
            return await Task.FromResult(response);
        }
        public async override Task<ResponseGetListLKSecretUpToLoggin> GetListLKSecretUpToLoggin(RequestGetListLKSecretUpToLoggin request, ServerCallContext context)
        {
            var response = new ResponseGetListLKSecretUpToLoggin();

            var lookUp = _unitOfWork.Repository<LKSecretLevel>().GetAllAsNoTracking(x => x.State == State.NotDeleted).ToList();
            var mySecret = lookUp.Where(x => Guid.Parse(request.LKSecretId) == x.Id).FirstOrDefault();
            if (mySecret == null)
            {
                return response;
            }
            var resposeSecret = lookUp.Where(x => x.Weight <= mySecret.Weight);

            foreach (var item in resposeSecret)
            {
                response.LKSecretIds.Add(item.Id.ToString());  
            }

            return response;


            
        }

    }
}
