using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.EvenFeatures.Command.GetAll
{
    public class GetAllEvenResponse : ResponsePagination
    {
        public List<GetAllEvenDto> AllEvenList { get; set; } = new List<GetAllEvenDto>();

    }
    public class GetAllEvenDto
    {
        public Guid Id { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Code { get; set; }
        public string? TableName { get; set; }  
        public HistoryAction? HistoryAction { get; set; }
        public Guid CreatedBy { get; set; }
        public string? UserName { get; set; }
        public TeamMemberType? UserNameType { get; set; }
        public DateTime? Date { get; set; }
        public StudyType? StudyType { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? Note { get; set; }

        public OrgTypeEven? OrgType { get; set; }
        public Guid? StudyId { get; set; }
        public Guid? ToTeamMemberId { get; set; }
        public Guid? ToTeamMemberUserId { get; set; }
        public string? ToTeamMemberUserName { get; set; }
        public int? ToTeamMemberType { get; set; }

    }
}
