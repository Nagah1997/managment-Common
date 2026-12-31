CREATE VIEW [vw_SharesKPIs] AS

WITH 
ActiveShares AS (
    SELECT 
        Id, 
        CreatedOn, 
        FinalReplyDate, 
        FinalReplyTime, 
        RefrencType,
        CAST(CONCAT(CAST(FinalReplyDate AS DATE), ' ', CAST(FinalReplyTime AS TIME)) AS DATETIME2) AS Deadline
    FROM [4eplatform.masharakat].[dbo].[Shares]
    WHERE State = 0
),
ActiveReplies AS (
    SELECT 
        Id,
        ShareId,
        CreatedOn
    FROM [4eplatform.masharakat].[dbo].[ShareMemberReplies]
    WHERE State = 0
),

ShareMetrics AS (
    SELECT 
        s.Id AS ShareId,
        s.RefrencType,
        s.Deadline,
        s.CreatedOn AS ShareCreatedOn,
        r.Id AS ReplyId,
        r.CreatedOn AS ReplyDate,
        DATEDIFF(MINUTE, s.CreatedOn, r.CreatedOn) AS ReplyTimeMinutes,
        CASE WHEN r.CreatedOn <= s.Deadline THEN 1 ELSE 0 END AS IsOnTimeReply,
        CASE WHEN r.CreatedOn >  s.Deadline THEN 1 ELSE 0 END AS IsOverdueReply
    FROM ActiveShares s
    LEFT JOIN ActiveReplies r ON s.Id = r.ShareId
),

AllScopes AS (
    SELECT 1 AS Scope, * FROM ShareMetrics WHERE RefrencType IN (1, 4)
    UNION ALL
    SELECT 2 AS Scope, * FROM ShareMetrics WHERE RefrencType IN (2, 4)
    UNION ALL
    SELECT 3 AS Scope, * FROM ShareMetrics WHERE RefrencType IN (3, 4)
),

-- 1) All-Time Metrics (Base values returned to the UI)
AllTimeMetrics AS (
    SELECT 
        Scope,
        COUNT(DISTINCT ShareId)                                                          AS TotalShares,
        ISNULL(CAST(SUM(IsOnTimeReply) * 100.0 / NULLIF(COUNT(ReplyId), 0) AS FLOAT), 0) AS OnTimeReplyRate,
        ISNULL(CAST(AVG(CAST(ReplyTimeMinutes AS FLOAT)) / 60.0 AS FLOAT), 0)            AS AverageReplyTime,
        ISNULL(SUM(IsOverdueReply), 0)                                                   AS OverdueRepliesCount
    FROM AllScopes
    GROUP BY Scope
),

MonthlyMetrics AS (
    SELECT 
        Scope,
        CAST(FORMAT(ShareCreatedOn, 'yyyy-MM-01') AS DATE)                               AS MonthDate,
        COUNT(DISTINCT ShareId)                                                          AS TotalShares,
        ISNULL(CAST(SUM(IsOnTimeReply) * 100.0 / NULLIF(COUNT(ReplyId), 0) AS FLOAT), 0) AS OnTimeReplyRate,
        ISNULL(CAST(AVG(CAST(ReplyTimeMinutes AS FLOAT)) / 60.0 AS FLOAT), 0)            AS AverageReplyTime,
        ISNULL(SUM(IsOverdueReply), 0)                                                   AS OverdueRepliesCount
    FROM AllScopes
    GROUP BY Scope, CAST(FORMAT(ShareCreatedOn, 'yyyy-MM-01') AS DATE)
),

CurrentMonth AS (
    SELECT * FROM MonthlyMetrics
    WHERE MonthDate = CAST(FORMAT(GETDATE(), 'yyyy-MM-01') AS DATE)
),

LastMonth AS (
    SELECT * FROM MonthlyMetrics
    WHERE MonthDate = CAST(FORMAT(DATEADD(MONTH, -1, GETDATE()), 'yyyy-MM-01') AS DATE)
)

SELECT
    a.Scope,

    a.TotalShares,
    CAST(ISNULL(c.TotalShares, 0) - ISNULL(l.TotalShares, 0) AS FLOAT) AS TotalShares_ChangePercent,

    a.OnTimeReplyRate,
    CAST(ROUND(ISNULL(c.OnTimeReplyRate, 0) - ISNULL(l.OnTimeReplyRate, 0), 2) AS FLOAT) AS OnTimeReplyRate_ChangePercent,

    a.AverageReplyTime,
    CAST(ROUND(ISNULL(c.AverageReplyTime, 0) - ISNULL(l.AverageReplyTime, 0), 2) AS FLOAT) AS AverageReplyTime_ChangePercent,

    a.OverdueRepliesCount,
    CAST(ISNULL(c.OverdueRepliesCount, 0) - ISNULL(l.OverdueRepliesCount, 0) AS FLOAT) AS OverdueRepliesCount_ChangePercent

FROM AllTimeMetrics a
LEFT JOIN CurrentMonth c ON a.Scope = c.Scope
LEFT JOIN LastMonth l ON a.Scope = l.Scope;
