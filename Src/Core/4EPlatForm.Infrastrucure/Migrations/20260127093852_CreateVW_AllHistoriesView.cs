using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4EPlatForm.Infrastrucure.Migrations
{
    /// <inheritdoc />
    public partial class CreateVW_AllHistoriesView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            CREATE OR ALTER VIEW dbo.VW_AllHistories
            AS
            -- =======================
            -- Study Histories
            -- =======================
            SELECT
                sh.Id,
                sh.HistoryAction,
                sh.TableName,
                sh.OldValue,
                sh.NewValue,
                sh.RecordId,
                sh.CreatedBy,
                sh.CreatedOn,
                sh.ToTeamMemberId,
                sh.StudyId,
                sh.Note,
                sh.Action,
                COALESCE(sh.FromMemberType, tm.TeamMemberType) AS FromMemberType,
                toTM.UserId AS ToTeamMemberUserId,
                toTM.TeamMemberType AS ToTeamMemberType,
                NULL AS DocumentArchiveId,
                s.Code AS StudyCode,
                s.TransactionNumber AS StudyTransactionNumber,
                s.StudyType AS StudyType,
                NULL AS TaskId,
                NULL AS TaskMemberId,
                NULL AS Status,
                NULL AS ShareId,
                'StudyHistories' AS SourceTable,
                1 As NumberTable
            FROM [4EPlatform.Studies].[dbo].[StudyHistories] sh
            LEFT JOIN [4EPlatform.Studies].[dbo].[Studies] s
                ON sh.StudyId = s.Id
            LEFT JOIN [4EPlatform.Studies].[dbo].[TeamMembers] toTM
                ON sh.ToTeamMemberId = toTM.Id
            OUTER APPLY (
                SELECT TOP 1 tm.TeamMemberType
                FROM [4EPlatform.Studies].[dbo].[TeamMembers] tm
                WHERE tm.StudyId = sh.StudyId
                  AND tm.UserId = sh.CreatedBy
                ORDER BY tm.MemberWeight ASC
            ) tm
            
            UNION ALL
            
            -- =======================
            -- Document Archive Histories
            -- =======================
            SELECT
                dh.Id,
                dh.HistoryAction,
                dh.TableName,
                dh.OldValue,
                dh.NewValue,
                dh.RecordId,
                dh.CreatedBy,
                dh.CreatedOn,
                NULL AS ToTeamMemberId,
                NULL AS StudyId,
                NULL AS Note,
                NULL AS Action,
                NULL AS FromMemberType,
                NULL AS ToTeamMemberUserId,
                NULL AS ToTeamMemberType,
                dh.DocumentArchiveId,
                NULL AS StudyCode,
                NULL AS StudyTransactionNumber,
                NULL AS StudyType,
                NULL AS TaskId,
                NULL AS TaskMemberId,
                NULL AS Status,
                NULL AS ShareId,
                'DocumentArchiveHistories' AS SourceTable,
                2 As NumberTable
            FROM [4EPlatform.DocumentArchive].[dbo].[DocumentArchiveHistories] dh
            
            UNION ALL
            
            -- =======================
            -- Task Histories
            -- =======================
            SELECT
                th.Id,
                th.HistoryAction,
                th.TableName,
                th.OldValue,
                th.NewValue,
                th.RecordId,
                th.CreatedBy,
                th.CreatedOn,
                NULL AS ToTeamMemberId,
                NULL AS StudyId,
                th.Note AS Action,
                th.Note,
                NULL AS FromMemberType,
                NULL AS ToTeamMemberUserId,
                NULL AS ToTeamMemberType,
                NULL AS DocumentArchiveId,
                NULL AS StudyCode,
                NULL AS StudyTransactionNumber,
                NULL AS StudyType,
                th.TaskId,
                th.TaskMemberId,
                th.Status,
                NULL AS ShareId,
                'TaskHistories' AS SourceTable,
                3 As NumberTable
            FROM [4eplatform.task].[dbo].[TaskHistories] th
            
            UNION ALL
            
            -- =======================
            -- Share Histories
            -- =======================
            SELECT
                sh.Id,
                sh.HistoryAction,
                sh.TableName,
                sh.OldValue,
                sh.NewValue,
                sh.RecordId,
                sh.CreatedBy,
                sh.CreatedOn,
                NULL AS ToTeamMemberId,
                NULL AS StudyId,
                NULL AS Note,
                NULL AS Action,
                NULL AS FromMemberType,
                NULL AS ToTeamMemberUserId,
                NULL AS ToTeamMemberType,
                NULL AS DocumentArchiveId,
                NULL AS StudyCode,
                NULL AS StudyTransactionNumber,
                NULL AS StudyType,
                NULL AS TaskId,
                NULL AS TaskMemberId,
                NULL AS Status,
                sh.ShareId,
                'ShareHistories' AS SourceTable,
                4 As NumberTable
            FROM [4eplatform.masharakat].[dbo].[ShareHistories] sh;
        ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.VW_AllHistories;");
        }
    }
}
