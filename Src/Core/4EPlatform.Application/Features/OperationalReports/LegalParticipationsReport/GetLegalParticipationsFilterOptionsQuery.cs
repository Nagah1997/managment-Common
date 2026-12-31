using MediatR;

namespace _4EPlatform.Application.Features.OperationalReports.LegalParticipationsReport
{
    public class GetLegalParticipationsFilterOptionsQuery : IRequest<Result<LegalParticipationsFilterOptionsResponse>>
    {
    }
}
