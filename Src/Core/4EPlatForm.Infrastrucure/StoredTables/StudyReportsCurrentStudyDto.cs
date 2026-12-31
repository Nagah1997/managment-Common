namespace _4EPlatform.Infrastrucure.StoredTables
{
    public class StudyReportsCurrentStudyDto
    {
        public Guid Id { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Title { get; set; }
        public string? Code { get; set; }
        public int StudyType { get; set; }
        public int StudyWeight { get; set; }

        public Guid? LKTransactionTypeId { get; set; }
        public string? TransactionTypeNameAr { get; set; }
        public string? TransactionTypeNameEn { get; set; }

        public int StudyStatus { get; set; }
        public DateTime FinalDate { get; set; }

        public Guid? LKStudyDirectionId { get; set; }
        public string? StudyDirectionNameAr { get; set; }
        public string? StudyDirectionNameEn { get; set; }

        public Guid? LKTransactionLevelId { get; set; }
        public string? TransactionLevelNameAr { get; set; }
        public string? TransactionLevelNameEn { get; set; }

        public Guid? LKSecretLevelId { get; set; }
        public string? SecretLevelNameAr { get; set; }
        public string? SecretLevelNameEn { get; set; }

        public int TotalCount { get; set; }
    }
}
