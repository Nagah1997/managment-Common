using MediatR;

namespace _4EPlatform.Application.Features.OperationalReports.StudyParticipationsReport
{
    public class GetStudyParticipationsFilterOptionsQuery : IRequest<Result<StudyParticipationsFilterOptionsResponse>>
    {
    }
}
