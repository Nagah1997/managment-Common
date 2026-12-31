using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.View
{
    public class AllHistoryView
    {
        public Guid Id { get; set; }
        public HistoryAction? HistoryAction { get; set; }
        public string? TableName { get; set; }

        public string? OldValue { get; set; }
        public string? NewValue { get; set; }

        public Guid? RecordId { get; set; }

        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }

        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }

        public Guid? StudyId { get; set; }
        public string? StudyCode { get; set; }
        public string? StudyTransactionNumber { get; set; }
        public string? Note { get; set; }
        public StudyType? StudyType { get; set; }

        public Guid? TaskId { get; set; }
        public Guid? ShareId { get; set; }
        public Guid? ToTeamMemberId { get; set; }
        public Guid? ToTeamMemberUserId { get; set; }

        public int? ToTeamMemberType { get; set; }

        public TeamMemberType? FromMemberType { get; set; }

        public string SourceTable { get; set; }
        public int NumberTable { get; set; }
    }
}
