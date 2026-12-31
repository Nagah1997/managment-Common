using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.StoredTables
{
    public class ClanderItemDto
    {
        public string SourceType { get; set; }

        public Guid Id { get; set; }

        public string? Title { get; set; }

        public string? NameEn { get; set; }

        public string? NameAr { get; set; }

        public int? StatusCode { get; set; }

        public bool? IsFinished { get; set; }

        public DateTime? RelevantDate { get; set; }

        public Guid? ResponsibleUserId { get; set; }

        public string? ResponsibleUserName { get; set; }

        public string? ResponsibleImageUrl { get; set; }

        public string? ResponsibleFullName { get; set; }

        public Guid? SupervisorUserId { get; set; }

        public string? SupervisorUserName { get; set; }

        public string? SupervisorImageUrl { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public string? TaskTypeNameAr { get; set; }

        public string? TaskTypeNameEn { get; set; }

        public int? JudgmentCount { get; set; }

        public int? StudyType { get; set; }

        public int? TeamMemberType { get; set; }

        public string? ItemType { get; set; }

        public int? PleadingData { get; set; }
        public int? BlogType { get; set; }
    }
}
