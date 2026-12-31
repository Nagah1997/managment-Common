namespace _4EPlatform.Application.Features.TasksWithStatistics.Query.GetTasksReport
{
    public class GetTasksReportsDTO
    {
        public Guid Id { get; set; }
        public string? NameAr { get; set; }
        public decimal Weight { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public TimeSpan Time { get; set; }
        public int Status { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int TaskNumber { get; set; }
        public Guid TaskTypeId { get; set; }
        public Guid OwnerId { get; set; }
        public string? CaseCodes { get; set; }

        public string? UserName { get; set; }
        public string? UserImageUrl { get; set; }


        public string? TaskTypeNameAr { get; set; }
        public string? TaskTypeNameEn { get; set; }

        public Guid UserId { get; set; }
        public DateTime DeliveryDate { get; set; } = DateTime.MinValue;

        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
    }
}
