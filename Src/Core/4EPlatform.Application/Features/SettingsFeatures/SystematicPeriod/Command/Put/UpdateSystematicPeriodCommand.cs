namespace _4EPlatform.Application.Features.SettingsFeatures.SystematicPeriod.Command.Put
{
    public class UpdateSystematicPeriodCommand : IRequest<Result<UpdateSystematicPeriodResponse>>
    {

        public Guid Id { get; set; }
        public UpdateSystematicPeriodRequest Request { get; set; }

        public UpdateSystematicPeriodCommand(UpdateSystematicPeriodRequest request, Guid id)
        {
            Request = request;
            Id = id;
        }
    }
}
