using DocumentFormat.OpenXml.Bibliography;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.OperationalReports.LegallReport.Session
{

    public class SessionListDto
    {
        public Guid SessionId { get; set; }
        public string? SessionNumber { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan? SessionTime { get; set; }
        public int? SessionResult { get; set; }
        public int? SessionStatus { get; set; }

        public string? CaseCode { get; set; }
        public string? CaseName { get; set; }
        public int? CaseStatus { get; set; }
        public bool IsClaimed { get; set; }

        public Guid? LawsuitTypeId { get; set; }
        public string? LawsuitTypeEn { get; set; }
        public string? LawsuitTypeAr { get; set; }

        public string? PleadingStageName { get; set; }
        public int? PleadingStageType { get; set; }

        public DateTime? FromRegulatoryDuration { get; set; }
        public DateTime? ToRegulatoryDuration { get; set; }
        public int? RegulatoryDurationDays { get; set; }
        public string? RegulatoryDurationName { get; set; }

        public bool? IsAttended { get; set; }
        public int? AttendanceStatus { get; set; }

        public string? JudgmentComment { get; set; }
        public int? JudgmentStatus { get; set; }

        // ✅ مع بيانات المستخدم
        public SessionRepresentativeDto? Researcher { get; set; }
        public SessionRepresentativeDto? Representativ { get; set; }
        public List<SessionListDtoCasePersonDto>? Litigants { get; set; }
        public int? CaseResult { get; set; }

        public List<CaseStageAttachmentsDto> ? CaseStageAttachments { get; set; } = new List<CaseStageAttachmentsDto>();
    }
    public class SessionRepresentativeDto
    {
        public Guid? UserId { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public string? ImageUrl { get; set; }
        public int? TeamMemberType { get; set; }
        public bool IsResearcher { get; set; }
        public bool IsRepresentative { get; set; }
    }

  
    public class SessionListSqlDto
    {
        // معلومات الجلسة
        public Guid? SessionId { get; set; }
        public string? SessionNumber { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan? SessionTime { get; set; }
        public int? SessionResult { get; set; }
        public int? SessionStatus { get; set; }

        // معلومات القضية
        public string? CaseCode { get; set; }
        public string? CaseName { get; set; }
        public int? CaseStatus { get; set; }
        public bool IsClaimed { get; set; }

        // نوع الدعوى
        public string? LawsuitTypeId { get; set; }
        public string? LawsuitTypeEn { get; set; }
        public string? LawsuitTypeAr { get; set; }

        // المرحلة
        public string? PleadingStageId { get; set; }
        public string? PleadingStageName { get; set; }
        public string? PleadingStageType { get; set; }

        // المدد النظامية
        public DateTime? FromRegulatoryDuration { get; set; }
        public DateTime? ToRegulatoryDuration { get; set; }
        public int? RegulatoryDurationDays { get; set; }
        public string? RegulatoryDurationName { get; set; }

        // حضور الجلسة
        public bool? IsAttended { get; set; }
        public int? AttendanceStatus { get; set; }

        // منطوق الحكم
        public string? JudgmentComment { get; set; }
        public int? JudgmentStatus { get; set; }

        // JSON Fields (مع بيانات المستخدم)
        
        public string? Researcher { get; set; }
        public string? Representativ { get; set; }
        public string? Litigants { get; set; }
        public int? CaseResult { get; set; }
        public string? CaseStageAttachments { get; set; } 


    }

    // ============================================================
    // DTO النهائي للعرض
    // ============================================================

    public class SessionListDtoCasePersonDto
    {
        public Guid PersonId { get; set; }
        public string? Name { get; set; }
        public string? IdentityNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public int? PersonType { get; set; }                    // مدعي / مدعى عليه
        public int PersonTypeId { get; set; }
    }

    public class SessionListDtoCasePersonSqlDto
    {
        public string PersonId { get; set; }
        public string? Name { get; set; }
        public string? IdentityNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PersonType { get; set; }                    // مدعي / مدعى عليه
        public string? PersonTypeId { get; set; }
    }

    public class SessionRepresentativeSqlDto
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public string? UserName { get; set; }
        public string? ImageUrl { get; set; }
        public string? TeamMemberType { get; set; }
        public bool IsResearcher { get; set; }
        public bool IsRepresentative { get; set; }
    }

    public class CaseStageAttachmentsDto
    {

        public Guid ? AttachmentId { get; set;  }
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string? FileUrl { get; set; }
        public string? Description { get; set; }
    }
}


