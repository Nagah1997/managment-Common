using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.OperationalReports.TasksReport
{
    public class GetTasksReportQuery
    : IRequest<Result<GetTasksReportResponse>>
    {
        public TasksReportType ReportType { get; set; }

        public Guid? UserId { get; set; }

        public int? BlogType { get; set; }

        public string? BlogNameSearch { get; set; }

        public Guid? BlogId { get; set; }

        public int? StageType { get; set; }

        public Guid? StageId { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    public enum TasksReportType
    {
        Members = 1,
        Stages = 2
    }
}