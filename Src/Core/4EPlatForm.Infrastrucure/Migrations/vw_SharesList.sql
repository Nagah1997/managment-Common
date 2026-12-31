CREATE VIEW [vw_SharesList] AS

WITH 
ActiveShares AS (
    SELECT 
        Id, 
        ShareNumber,
        CreatedByRole,
        CreatedBy,
        RefrencId,
        RefrencType,
        CreatedOn AS ShareDate,
        FinalReplyDate, 
        FinalReplyTime, 
        ReminderSentCount,
        CompletionStatementRequestedCount,
        ShareStatus,
        FinishDate,
        UpdatedOn,
        CAST(CONCAT(CAST(FinalReplyDate AS DATE), ' ', CAST(FinalReplyTime AS TIME)) AS DATETIME2) AS DeadlineDate
    FROM [4eplatform.masharakat].[dbo].[Shares]
    WHERE State = 0
),
ReplyStats AS (
    SELECT 
        r.ShareId,
        COUNT(*) AS ActualReplies,
        MAX(r.CreatedOn) AS LatestReplyDate,
        AVG(DATEDIFF(HOUR, s.ShareDate, r.CreatedOn)) AS AvgReplyTimeHours
    FROM [4eplatform.masharakat].[dbo].[ShareMemberReplies] r
    JOIN ActiveShares s ON r.ShareId = s.Id
    WHERE r.State = 0
    GROUP BY r.ShareId
),
MembersStats AS (
    SELECT ShareId, COUNT(Id) AS TotalMembers
    FROM [4eplatform.masharakat].[dbo].[SharesMembers]
    WHERE State = 0
    GROUP BY ShareId
),
OrgsConcat AS (
    SELECT 
        sm.ShareId,
        STRING_AGG(org.NameAr, ', ') AS OrgsNames,
        STRING_AGG(CAST(sm.OrgId AS VARCHAR(36)), ',') AS OrgIds
    FROM [4eplatform.masharakat].[dbo].[SharesMembers] sm
    JOIN [4EPlatform.ControlPanel.OrgHierarchy].[dbo].[OrganizationHierarchys] org ON sm.OrgId = org.Id
    WHERE sm.State = 0 AND org.State = 0
    GROUP BY sm.ShareId
),
ShareMetrics AS (
    SELECT 
        s.Id AS ShareId,
        s.RefrencId,
        s.CreatedBy,
        s.RefrencType,
        s.ShareNumber,
        s.CreatedByRole,
        s.ShareDate,
        
        LTRIM(RTRIM(CONCAT(ISNULL(u.FirstName, ''), ' ', ISNULL(u.SecondName, ''), ' ', ISNULL(u.ThirdName, ''), ' ', ISNULL(u.ForthName, '')))) AS UserName,
        u.ImageUrl AS UserImageUrl,
        
        c.CaseName,
        c.Code AS CaseCode,
        latestStage.PleadingType,
        
        st.Code AS StudyCode,
        
        o.OrgsNames,
        o.OrgIds,
        
        CASE 
            WHEN ISNULL(rs.ActualReplies, 0) = 0 THEN 3 
            WHEN rs.ActualReplies < ms.TotalMembers THEN 4 
            WHEN rs.LatestReplyDate > s.DeadlineDate THEN 7
            ELSE 5 
        END AS ReplyStatus,
        
        CASE 
            WHEN ISNULL(rs.LatestReplyDate, GETDATE()) > s.DeadlineDate THEN CAST(1 AS BIT) 
            ELSE CAST(0 AS BIT) 
        END AS IsLate,
        
        ISNULL(rs.AvgReplyTimeHours, 0) AS ReplyTimeHours,
        s.ReminderSentCount,
        s.CompletionStatementRequestedCount,
        s.FinishDate

    FROM ActiveShares s
    LEFT JOIN ReplyStats rs ON s.Id = rs.ShareId
    LEFT JOIN MembersStats ms ON s.Id = ms.ShareId
    LEFT JOIN OrgsConcat o ON s.Id = o.ShareId
    LEFT JOIN [4EPlatform.ControlPanel.UserManagement].[dbo].[Users] u ON s.CreatedBy = u.Id
    LEFT JOIN [4EPlatform.Legal].[dbo].[Cases] c ON s.RefrencId = c.Id AND s.RefrencType = 2 AND c.State = 0
    OUTER APPLY (
        SELECT TOP 1 ps.NameAr AS PleadingType
        FROM [4EPlatform.Legal].[dbo].[CaseStages] cs
        LEFT JOIN [4EPlatform.Legal].[dbo].[PleadingStages] ps ON cs.LKPleadingStageId = ps.Id
        WHERE cs.CaseId = c.Id AND cs.State = 0
        ORDER BY cs.CreatedOn DESC
    ) latestStage
    LEFT JOIN [4EPlatform.Studies].[dbo].[Studies] st ON s.RefrencId = st.Id AND s.RefrencType = 1 AND st.State = 0
),
Scope1Data AS ( SELECT 1 AS Scope, RefrencId, CreatedBy, OrgIds, ShareNumber, CreatedByRole, CaseName, CaseCode, PleadingType, StudyCode, UserName, UserImageUrl, OrgsNames, ShareDate, ReplyStatus, IsLate, ReplyTimeHours, ReminderSentCount, CompletionStatementRequestedCount, FinishDate FROM ShareMetrics WHERE RefrencType IN (1, 4) ),
Scope2Data AS ( SELECT 2 AS Scope, RefrencId, CreatedBy, OrgIds, ShareNumber, CreatedByRole, CaseName, CaseCode, PleadingType, StudyCode, UserName, UserImageUrl, OrgsNames, ShareDate, ReplyStatus, IsLate, ReplyTimeHours, ReminderSentCount, CompletionStatementRequestedCount, FinishDate FROM ShareMetrics WHERE RefrencType IN (2, 4) ),
Scope3Data AS ( SELECT 3 AS Scope, RefrencId, CreatedBy, OrgIds, ShareNumber, CreatedByRole, CaseName, CaseCode, PleadingType, StudyCode, UserName, UserImageUrl, OrgsNames, ShareDate, ReplyStatus, IsLate, ReplyTimeHours, ReminderSentCount, CompletionStatementRequestedCount, FinishDate FROM ShareMetrics WHERE RefrencType IN (3, 4) ),

AllScopes AS (
    SELECT * FROM Scope1Data
    UNION ALL SELECT * FROM Scope2Data
    UNION ALL SELECT * FROM Scope3Data
)

SELECT * FROM AllScopes;
