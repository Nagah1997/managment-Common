namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksWithStatistics
{
    public class GetTasksStatisticsRequest
    {

        public DateTime? ReceivedDateFrom { get; set; }
        public DateTime? ReceivedDateTo { get; set; }
        public List<int>? Status { get; set; }
        public List<Guid>? TaskAssignmentId { get; set; }
        public List<Guid>? TaskTypes { get; set; }
        public List<Guid>? TaskCaseIds { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
    public enum taskStatus
    {
        Incoming = 1,        // وارد
        InProgress = 2,      // قيد التنفيذ
        UnderReview = 3,     // قيد المراجعة
        Returned = 4, // معادة
        Archived = 5,  //مؤرشفه
        Draft = 6
    }
}
