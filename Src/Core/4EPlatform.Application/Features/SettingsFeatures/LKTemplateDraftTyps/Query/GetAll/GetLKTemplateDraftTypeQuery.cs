namespace _4EPlatform.Application.Features.SettingsFeatures.LKTemplateDraftTyps.Query.GetAll
{
    public class GetLKTemplateDraftTypeQuery : IRequest<Result<GetAllLkTemplateDraftTypeResponse>>
    {
        public GetAllTemplateDraftTypeRequest requestdto { get; set; }

        public GetLKTemplateDraftTypeQuery(GetAllTemplateDraftTypeRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }
}
