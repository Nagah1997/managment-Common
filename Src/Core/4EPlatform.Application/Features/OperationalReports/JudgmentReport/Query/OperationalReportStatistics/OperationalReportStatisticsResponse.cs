using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.OperationalReports.JudgmentReport.Query.OperationalReportStatistics
{
    public class OperationalReportStatisticsResponse
    {
        public int? TasksInProgress { get; set; }
        public int? TasksCompleted { get; set; }
        public int? TotalJudgments { get; set; }
        public decimal? CompletionPercentage { get; set; }
    }
}
