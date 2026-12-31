
using _4EPlatform.Domain.Models.LookUp;
using _4EPlatform.Domain.Models.LookUp.SettingFilters;
using _4EPlatform.Domain.Models.SLA;
using _4EPlatform.Infrastrucure.StoredTables;
using _4EPlatform.Domain.Models.User;
using _4EPlatform.Domain.Models.Chatbot;
using _4EPlatform.Domain.View;
using _4EPlatForm.Infrastrucure.StoredTables;

namespace Infrastrucure.Context
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }
        public virtual DbSet<LKProject> LKProject { get; set; }
        public virtual DbSet<LKSecretLevel> LKSecretLevel { get; set; }
        public virtual DbSet<LKStudyFilterColumn> LKStudyFilterColumns { get; set; }
        public virtual DbSet<LKStudyDirection> LKStudyDicration { get; set; }
        public virtual DbSet<LKTeamMemberType> StudyTeamMemberType { get; set; }
        public virtual DbSet<LKTransactionLevel> LKTransactionLevels { get; set; }
        public virtual DbSet<LKTransactionType> LKTransactionTypes { get; set; }
        public virtual DbSet<LkUpdateDocumentRequest> LkUpdateDocumentRequests { get; set; }
        public virtual DbSet<OpeningKey> OpeningKey { get; set; }
        public virtual DbSet<LkAttachmentType> LkAttachmentTypes { get; set; }
        public virtual DbSet<TemplateDraftType> TemplateDraftTypes { get; set; }
        public virtual DbSet<DefaultUser> DefaultUsers { get; set; }
        public virtual DbSet<SettingFilter> SettingFilters { get; set; }
        public virtual DbSet<SettingFilterColumn> SettingFilterColumns { get; set; }
        public virtual DbSet<RegularPeriod> RegularPeriod { get; set; }
        public virtual DbSet<SystematicPeriod> SystematicPeriod { get; set; }
        public virtual DbSet<LKIdentityType> LKIdentityTypes { get; set; }
        public virtual DbSet<Usersubstitute> Usersubstitutes { get; set; }
        public virtual DbSet<ChatConversation> ChatConversations { get; set; }
        public virtual DbSet<ChatMessage> ChatMessages { get; set; }
        public virtual DbSet<ChatMessageAttachment> ChatMessageAttachments { get; set; }
        public virtual DbSet<SharesKpiViewEntity> SharesKPIs { get; set; }
        public virtual DbSet<SharesListViewEntity> SharesLists { get; set; }
        public virtual DbSet<StudyReportsCurrentStudyDto> StudyReportsCurrentStudies { get; set; }
        public virtual DbSet<JudgmentReportsBlogArchiveDto> JudgmentReportsBlogArchives { get; set; }
        public virtual DbSet<JudgmentReportsReturnedJudgmentDto> JudgmentReportsReturnedJudgments { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContext).Assembly);

            modelBuilder.Entity<AllHistoryView>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("VW_AllHistories");
                entity.Ignore(x => x.UpdatedBy);
                entity.Ignore(x => x.UpdatedOn);
            });

            modelBuilder.Entity<SharesKpiViewEntity>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_SharesKPIs");
            });

            modelBuilder.Entity<SharesListViewEntity>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_SharesList");
            });

            modelBuilder.Entity<StudyReportsCurrentStudyDto>(entity =>
            {
                entity.HasNoKey();
            });
            modelBuilder.Entity<ClanderItemDto>(entity =>
            {
                entity.HasNoKey();
            });

            modelBuilder.Entity<OperationalReportStatisticsDto>(entity =>
            {
                entity.HasNoKey();
            });


            modelBuilder.Entity<CaseStatisticsDto>()
                .HasNoKey()
                .ToView(null);  // مش View، بس عشان نستخدم SqlQuery
            modelBuilder.Entity<SessionStatisticsDto>()
                .HasNoKey()
                .ToView(null);  // مش View، بس عشان نستخدم SqlQuery
            modelBuilder
                .Entity<CaseNewsPaperStatisticsDto>()
            .HasNoKey()
            .ToView(null);
            modelBuilder.Entity<JudgmentStatisticsDto>()
           .HasNoKey()
           .ToView(null);
            modelBuilder.Entity<ExecutionStatisticsDto>()
          .HasNoKey()
          .ToView(null);
            modelBuilder.Entity<JudgmentReportsOverviewKpisDto>()
          .HasNoKey()
          .ToView(null);
            modelBuilder.Entity<JudgmentReportsBlogArchiveDto>(entity =>
            {
                entity.HasNoKey();
            });
            modelBuilder.Entity<JudgmentReportsReturnedJudgmentDto>(entity =>
            {
                entity.HasNoKey();
            });
        }


        public bool AllMigrationsApplied()
        {
            var applied = this.GetService<IHistoryRepository>()
                .GetAppliedMigrations()
                .Select(m => m.MigrationId);

            var total = this.GetService<IMigrationsAssembly>()
                .Migrations
                .Select(m => m.Key);

            return !total.Except(applied).Any();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }
        public void Migrate()
        {
            this.Database.Migrate();
        }
    }
}
