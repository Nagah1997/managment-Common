using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.OperationalReports.TasksReport
{
    public class GetTasksReportResponse : ResponsePagination
    {
        public List<MemberTasksReportDto> Members { get; set; } = new();

        public List<TeamTasksReportDto> Stages { get; set; } = new();
    }
    public class MemberTasksReportDto
    {
        public Guid ReportId { get; set; }
        public Guid MemberId { get; set; }
        public string? MemberName { get; set; }
        public string? MemberImg { get; set; }

        public Guid BlogId { get; set; }
        public string? BlogName { get; set; }

        public int BlogType { get; set; }
        public int PublishType { get; set; }

        public int TaskCount { get; set; }
        public int CompletedCount { get; set; }
        public decimal CompletionPercentage { get; set; }

        public List<MemberStageDto> Stages { get; set; } = new();
    }
    public class MemberStageDto
    {
        public Guid ReportId { get; set; }
        public Guid StageId { get; set; }
        public int StageType { get; set; }
    }

    public class TeamTasksReportDto
    {
        public Guid StageId { get; set; }

        public int StageType { get; set; }

        public Guid BlogId { get; set; }

        public string BlogName { get; set; }

        public int BlogType { get; set; }

        public int PublishType { get; set; }

        public int TaskCount { get; set; }

        public int CompletedCount { get; set; }

        public decimal CompletionPercentage { get; set; }


    }
    public class TeamTasksReportDbDto
    {
        public Guid StageId { get; set; }
        public int TeamType { get; set; }
        public Guid BlogId { get; set; }
        public string BlogName { get; set; }
        public int BlogType { get; set; }
        public int PublishType { get; set; }
        public int TaskCount { get; set; }
        public int CompletedCount { get; set; }
        public decimal CompletionPercentage { get; set; }
    }
}
