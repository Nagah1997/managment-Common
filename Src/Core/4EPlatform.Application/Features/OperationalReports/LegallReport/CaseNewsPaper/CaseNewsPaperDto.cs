using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.CaseNewsPaper
{
    public class CaseNewsPaperDto
    {

        public Guid Id { get; set; }
        public int SourceType { get; set; }
        public Guid ? CaseId { get; set; }

        public string? CaseName { get; set; }
        public DateTime CreatedOn { get; set; }   
        public DateTime? ApprovalDate { get; set; }
        public bool? IsApproved { get; set; }

        public int Status { get; set; }
        public DateTime? DateExchangeMemo { get; set; } // تيادل مذاكرات 

        public Guid? CaseTeamMemberId { get; set; }
        public int? TeamMemberType { get; set; }
        public Guid? UserId { get; set; }
        public string UserName { get; set; }
        public string UserImage { get; set; }

        public DateTime? DateofReceipt { get; set; }  // تاريخ الاستلام
        public int? CompletionDurationMinutes { get; set; }  // مدة الإنجاز (بالدقائق)

        public bool? IsFinished { get; set; }
        public string? CaseCode { get; set; }

    }
}
