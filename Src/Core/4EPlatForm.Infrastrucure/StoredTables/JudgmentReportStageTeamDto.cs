namespace _4EPlatForm.Infrastrucure.StoredTables
{
    public class JudgmentReportStageTeamDto
    {
        public int StageType { get; set; }
        public List<JudgmentReportTeamMemberDto> TeamMembers { get; set; } = new();
    }
}
