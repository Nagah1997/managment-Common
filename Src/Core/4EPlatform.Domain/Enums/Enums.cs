namespace Domain.Enums
{
    public enum State
    {
        NotDeleted,
        Deleted
    }
    public enum StatusEnum
    {
        FailedToSave,
        SavedSuccessfully,
        Exception,
        Success,
        Failed,
        FailedToFindTheObject,
        AlreadyExisting
    }

    public enum substituteTeamMemberType
    {

        LegalStudy = 1,
        LegalCertified = 2,
        Legalsubstitute = 3,

    }
    public enum StudyType
    {
        Internal = 1,
        External = 2,
        Shared = 3
    }

    public enum TeamMemberType
    {
        Study = 1,
        participant = 2,
        Certified = 3,
        SuperVisor = 4,
        ExternalParticipant = 5, // مشارك خارجي
        InternalConsultant = 6,// مستشار داخلي
        TechnicalOffice = 7,
        SecretaryTechnicalOffice = 9, // سكرتير المكتب الفني
        LegalSupervisor = 10,
        LegalStudy = 11,
        Legalparticipant = 12,
        LegalCertified = 13,
        LegalRepresntor = 14,
        LegalSecretary = 15
    }

    public enum OrgType
    {
        Study = 1,
        Shared = 2,
        ArchivedDocument = 3,
        Project = 4,
        Task = 5,
        Notification = 6,
        Transaction = 7,
        Legal = 8,
        Pleading = 9, // الترافع
        Execution = 10, // التنفيذ
        Users = 11, // المستخدمين
        Defence = 12, // الدفع
        //--------- تصنيف الأحكام ---------------------
        CollectionAndSorting = 13,  // الحصر والجمع
        Selection = 14, // الإنتقاء
        ClassificationAndProcessing = 15, // التنصيف والمعالجة النصية والشكلية
        FinalReview = 16, // المراجعة النهائية
        PreparingIndexes = 17, // إعداد الفهارس
        Directing = 18, // الأخراج
        Publishing = 19, // النشر
        bondLibrary = 20, // مكتبة الاسانيد
        StudiesReport = 21, // تقارير الدراسات
        LegalReport = 22, // تقارير التقاضي
        JudgmentReport = 23, // تقارير التصنيف والاحكام
        WorkSpaceCurrentPlog = 24, // مساحة العمل - المدونات الحالية
        Requests = 25, // الطلبات
        Judgments = 26, // الاحكام الواردة

    }
    public enum DefaultUserType
    {
        Study = 1,
        Shared = 2,
        ArchivedDocument = 3,
        PreviousStudy = 4,
        Legal = 5,
        Defense = 6,
        Basis = 7, // الاسانيد
        vacations = 8
    }
    public enum SettingFilterContext
    {
        None = 0,
        Inbox = 1,        // صندوق الوارد أو غير معالجة
        InProgress = 2,   // قيد الإعداد أو منظورة 
        Archived = 3,     //   السابقةأو  مؤرشفة أو منتهية أو مفروزه
        BasicNotifications = 4, // الإشعارات الأساسية
        CustomNotifications = 5, // الإشعارات المخصصة
        ProposedRulings = 6, //أحكام مقترحة للانتقاء
        ExcludedRulings = 7, //أحكام مستبعدة
        ReserveRulings = 8, // أحكام أحتياطية
        SelectedRulings = 9, //أحكام منتقاه
        WithdrawnJudgements = 10, //أحكام مسحوبة
        StudiesReportList = 11, // قائمة تقارير الدراسات
        OperationalStudiesReports = 12, // تقارير الدراسات التشغيلية
        StudyPerformanceReportsGroupe = 13, // تقارير أداء الدراسات مجمعة
        StudyPerformanceReportsAlone = 14, // تقارير أداء الدراسات منفصلة
        CasesReports = 15,                   // تقارير القضايا
        TasksReports = 16,                   // تقارير المهام
        MemosReports = 17,                   // تقارير المذكرات
        SessionsReports = 18,                // تقارير الجلسات
        ResponsesReports = 19,               // تقارير الردود
        ExecutionReports = 20,               // تقارير التنفيذ
        JudgmentsReports = 21,                // تقارير الأحكام
        OperationalReportsMembers = 22,        // تقارير التشغيلية - الأعضاء
        OperationalReportsTeams = 23,           // تقارير التشغيلية - الفرق
        BlogsArchiveOverview = 24,              // نظرة عامة أرشيف المدونات
        OperationalStudiesReportsGroups = 25, // تقارير الدراسات التشغيلية - المجموعات
        ReplayedJudgmentReportsGroup = 26, // تقارير الأحكام المردودة
        UnreleasedJudgment = 27,           //احكام غير مخرجة
        draft = 28, //المسودة
        extractedJudgment = 29, // احكام تم اخراجها
        CurrentPlog = 30, // المدونات الحالية
        UnPublished = 31,  //الأحكام الغير منشورة
        InprogressWithdrawal = 32,
        Published = 33,
        //-----------الأحكام الواردة---------------------------------
        InboxCourtOfAppealRulings = 34, // الأحكام الواردة لأحكام محكمة الاستئناف
        JudgmentsOfSupremeCourt = 35, //الأحكام الواردة لأحكام المحكمة العليا
        AuthorisedJudgmentsOfSupremeCourt = 36, //أحكام معتمدة الإستخدام لأحكام المحكمة العليا
        AuthorisedJudgmentsOfAppealCourt = 37, //أحكام معتمدة الإستخدام لأحكام المحكمة الاستئناف
        Decisions = 38, //القرارات
        AuthorisedJudgments = 39, // قرارات معتمدة الإستخدام
    }

    public enum PeriodType
    {
        Regular = 1,
        Systematic = 2


    }
    public enum AnalyticalPeriodType
    {
        Quarterly = 1,
        HalfYearly = 2,
        Yearly = 3,
        Custom = 4
    }
    public enum HistoryAction
    {
        Passing = 0,
        Returned = 1,
        Classification = 2,
        Archived = 3,
        DeleteStudy = 4,
        Post = 5,
        Put = 6,
        DeleteMember = 7,
        EdithSecretLevel = 8,
        PullStudy = 9,
        Sended = 10,
        Completed = 11,
        Deleted = 12,
    }

    public enum SystematicType
    {
        ProcessingAndTeamCreation = 1, // المعالجة وإنشاء الفريق

        StudyPreparation = 2,          // إعداد الدراسة
        StudyReview = 3,               // مراجعة الدراسة
        StudyApproval = 4,             // إعتماد الدراسة
        FinalStudyApproval = 5,        // الإعتماد النهائي للدراسة

        OpinionPreparation = 6,        // إعداد الرأي
        OpinionReview = 7,             // مراجعة الرأي
        OpinionApproval = 8,           // إعتماد الرأي

        StudyClassification = 9,       // تصنيف / تصنيف الدراسة
        StudyArchiving = 10,           // أرشفة / أرشفة الدراسة

        Rework = 11,                   // الإعادة
        ExternalReview = 12            // المراجعة الخارجية
    }
    public enum UserVacationStatues
    {
        // ساريه و مجدوله و منهيه 
        InProgress = 0,
        Finshed = 1,
        NotSatart = 2,

    }



    #region Cases

    public enum SessionStatus
    {
        Pending = 1,
        InProgress = 2,
        Finished = 3,

    }
    public enum CaseMemberProgress
    {
        Pending = 1,
        InProgress = 2,
        Finished = 3,
    }
    public enum CasePersonType
    {
        Plaintiff = 1, // مدعي
        Defendant = 2, // مدعى عليه
        Others = 3, // طرف ثالث
    }

    public enum SessionResult
    {
        Delay = 1, // تأجيل
        Deletion = 2, // شطب
        Judgment = 3, // حكم
    }
    public enum CaseResult
    {
        ForBOG = 1, // لصالح الديوان
        ForRival = 2, // لصالح الخصم
        ForBOGPartially = 3, // لصالح الديوان جزئيا
    }
    public enum CaseStatus
    {
        Incoming = 1,
        PendingTeamFormation = 2,//قيد تشكيل الفريق 
        UnderStudy = 3, // قيد الدراسة
        UnderPreparation = 4, // قيد الإعداد
        Returned = 5, // مردودة
        UnderReview = 6, // قيد المراجعة
        UnderApproval = 7, // قيد الإعتماد
        ApprovedForDeposit = 8, // إعتماد للإيداع
        AwaitingCourtResponse = 9, // بإنتظار رد المحكمة
        UnderFollowUp = 13, // قيد المتابعة
        AwaitingSessionReport = 14, // بإنتظار تقرير الجلسة
        AwaitingOpponentObjection = 15, // بإنتظار إعتراض الخصم
        StudyingAppealRequest = 16, // دراسة طلب إستئناف
        StudyingObjectionRequest = 17, // دراسة طلب إعتراض
        AwaitingResumptionDeadline = 18, // بإنتظار مهلة معاودة السير
        ProposingResumptionRequest = 19, // إقتراح طلب معاودة سير
        AwaitingFinalReport = 20, // بإنتظار التقرير الختامي
        ReviewingFinalReport = 21, // مراجعة التقرير الختامي
        CertifiedFinalReport = 22, // أعتماد التقرير الختامي
        UnderArchiving = 23, // قيد الأرشفة
        Archived = 24, // مؤرشفة
        AwaitingJudgmentCopy = 25, // بإنتظار نسخة الحكم
        Approved = 26, // إعتماد
        Deposited = 27, // تم الإيداع
        Finshed = 28, // تم الانتهاء من القضية  
        AwaitingRivalAppeal = 29,  // بانتظار استئناف الخصم
        Rejected = 30, // مرفوضة خاص بي الصحيفه
        Accepted = 31, // مقبولة خاص بي الصحيفه
        NewForExecution = 32,  // جديدة للتنفيذ
        PendingTeamFormationExecution = 33  // قيد تنفيذ فريق التنفيذ
    }
    public enum PleadingStatus // حالة المرافعة
    {
        NoAction = 1,
        EnterRequest = 2,    // استكمال الطلب
        SubmitRequest = 3,   // تقديم الطلب
        PlaceConsideration = 4,  // محل النظر
        AwaitingSession = 5,  // بانتظار الجلسة
        InTheSession = 6,  // في الجلسة
        verdictPronounced = 7, // تم النطق بالحكم
        VerdictReceived = 8, //تم استلام الحكم
        finished = 9 // تم الانتهاء من القضية

    }
    public enum TypeCase
    {
        InProgress = 2,
        Archive = 3
    }
    public enum ExecutionStatus // حالة التنفيذ
    {
        NoAction = 1,
        EnterRequest = 2,     // استكمال الطلب
        SubmitRequest = 3,   // تقديم الطلب
        PlaceConsideration = 4,  // محل النظر
        InProgress = 5,      // قيد التنفيذ
        AwaitingSession = 6,  // بانتظار الجلسة
        InTheSession = 7,  // في الجلسة
        verdictPronounced = 8, // تم النطق بالحكم
        finished = 9 // تم الانتهاء من القضية
    }
    #endregion

    #region JudgmentReports
    public enum JudgmentBlogType // نوع المدونة
    {
        Administrative = 1, // ادارية
        Executive = 2,       // تنفيذية
        Supreme = 3           // عليا
    }

    public enum JudgmentStageType // نوع المرحلة
    {
        CollectionAndSorting = 1,          // الحصر والجمع والفرز
        Selection = 2,                      // الانتقاء
        ClassificationAndProcessing = 3,    // التصنيف والمعالجة النصية والشكلية
        FinalReview = 4,                    // المراجعة النهائية
        PreparingIndexes = 5,               // إعداد الفهارس
        Directing = 6,                       // الإخراج
        Publishing = 7                       // النشر
    }
    #endregion


    public enum ActionType
    {
        // كارت الدراسات
        IncomingStudy = 1,                     // دراسة واردة
        AddNewStudy = 2,                       // إضافة دراسة جديدة
        TransferStudy = 3,                     // تمرير الدراسة
        ReplyStudy = 4,                        // رد الدراسة
        CompleteStudy = 5,                     // استكمال الدراسة
        ApproveStudy = 6,                      // اعتماد الدراسة
        ApproveExternalStudyOpinion = 7,       // إعتماد الرأي (للدراسة الخارجية)
        TransactionFollowUp = 8,               // التعقيب على المعاملة
        ApprovedStudyNotice = 9,               // دراسة معتمدة

        // كارت المهام
        AddNewTask = 10,                       // إضافة مهمة جديدة
        ReturnTaskForEdit = 11,                // رد المهمة للتعديل
        CompleteAndForwardTask = 12,           // إنهاء وإحالة المهمة
        UnassignTask = 13,                     // إلغاء إسناد المهمة

        // كارت الوثائق
        ReturnDocumentForCorrection = 14,      // رد الوثيقة للتصحيح

        // كارت المشاركات
        NewShareRequest = 15,                  // طلب مشاركة جديد
        AcceptShareRequest = 16,               // قبول طلب المشاركة
        RejectShareRequest = 17,               // رفض طلب المشاركة
        ReminderToSubmitStatement = 18,        // تذكير بتقديم الإفادة
        SubmitStatementAndReply = 19,          // تقديم الإفادة والرد
        RequestStatementCompletion = 20,       // طلب استكمال الإفادة
        UpdateFinalResponseDeadline = 21,      // تحديث مهلة الرد النهائي
        ReactivateParticipation = 22,          // إعادة تفعيل المشاركة

        // كارت الدفوع القانونية
        NewPlea = 23,                          // دفع جديد
        ReturnPleaForEdit = 24,                // رد الدفع للتعديل
        RejectPlea = 25,                       // رفض الدفع

        // كارت الأسانيد
        NewPrecedent = 26,                     // سند جديد
        ReturnPrecedentForEdit = 27,           // رد السند للتعديل
        RejectPrecedent = 28,                  // رفض السند

        // كارت الإجازات
        RegisterMemberLeave = 29,              // إجازة مستخدم
        AssignedAsSubstitute = 30,             // تم تعيينك كبديل

        // كارت الطلبات
        RequestExtension = 31,                 // طلب تمديد
        AcceptExtensionRequest = 32,           // قبول طلب التمديد
        RejectExtensionRequest = 33,           // رفض طلب التمديد

        // كارت إدارة التقاضي
        IncomingCase = 34,                     // قضية واردة
        AddNewCase = 35,                       // إضافة قضية جديدة
        TransferPleading = 36,                 // تمرير الصحيفة / المذكرة
        ReturnPleading = 37,                   // رد الصحيفة / المذكرة
        WithdrawPleading = 38,                 // سحب الصحيفة / المذكرة
        ApprovePleading = 39,                  // اعتماد الصحيفة / المذكرة
        ConfirmPleadingFiling = 40,            // تأكيد إيداع الصحيفة
        ConfirmPleadingAcceptance = 41,        // تأكيد قبول الصحيفة
        UpdateSessionTiming = 42,              // تحديث توقيت الجلسة
        AddSessionReport = 43,                 // إضافة تقرير الجلسة
        AddJudgmentCopy = 44,                  // إضافة نسخة الحكم
        RecommendClosureReport = 45,           // توصية بتقرير الاكتفاء
        AcceptClosureProposal = 46,            // قبول اقتراح الاكتفاء
        RejectClosureProposal = 47,            // رفض اقتراح الاكتفاء
        TransferFinalReport = 48,              // تمرير التقرير الختامي
        ApproveFinalReport = 49,               // اعتماد التقرير الختامي
        ReturnFinalReport = 50,                // رد التقرير الختامي
        DeleteDocumentFromCase = 51,           // حذف مستند من القضية
        ReplaceCaseTeamMember = 52,            // استبدال عضو في الفريق
        FormExecutionTeam = 53,                // تشكيل فريق التنفيذ
        StartExecution = 54,                   // بدء التنفيذ
        ExecutionCompleted = 55,               // تم التنفيذ
        JudgmentCopyDeadlineReached = 56,      // حلول موعد استلام نسخة الحكم
        OpponentMemoReceived = 57,             // ورود مذكرة من الخصم
        OpponentObjectionSubmitted = 58,       // تقديم اعتراض من الخصم
        ObjectionPeriodEnded = 59,             // انتهاء فترة الاعتراض
        ResumptionPeriodEnded = 60,            // انتهاء مدة معاودة السير
        OpponentRequestedResumption = 61,      // طلب الخصم معاودة السير
        MemoExchangeClosingReminder = 62,      // تذكير بقرب إغلاق تبادل المذكرات
        CaseReferred = 63,                     // قضية محالة
        AddNewCaseForParticipant = 88,         // إضافة قضية جديدة (للمشارك/المعتمد)
        AddNewCaseForRepresentative = 89,       // إضافة قضية جديدة (للممثل)

        // كارت إدارة تصنيف الأحكام ونشرها
        AddNewCompilation = 64,                // إضافة مدونة جديدة
        ApproveSorting = 65,                   // اعتماد الفرز
        StartSelectionPhase = 66,              // بدئ مرحلة للانتقاء
        ApproveSelection = 67,                 // اعتماد الانتقاء
        StartClassificationPhase = 68,         // بدئ مرحلة التصنيف والمعالجة
        ApproveClassification = 69,            // اعتماد التصنيف
        StartReviewPhase = 70,                 // بدئ مرحلة للمراجعة
        ApproveReview = 71,                    // اعتماد المراجعة
        ReturnJudgmentForEdit = 72,            // رد الحكم للتعديل
        ApproveArrangement = 73,               // اعتماد الترتيب
        StartIndexingPhase = 74,               // بدئ مرحلة إعداد الفهارس
        GenerateIndexes = 75,                  // توليد الفهارس
        ApproveIndexes = 76,                   // اعتماد الفهارس
        StartProductionPhase = 77,             // بدئ مرحلة للإخراج
        ApproveProduction = 78,                // اعتماد الإخراج
        StartPublishingPhase = 79,             // بدئ مرحلة النشر
        PublishCompilation = 80,               // نشر المدونة
        RequestJudgmentWithdrawal = 81,        // طلب سحب حكم منشور
        WithdrawJudgment = 82,                 // سحب الحكم
        AddCompilationMember = 83,             // إضافة عضو للفريق
        ReplaceCompilationMember = 84,         // استبدال عضو في الفريق
        MentionedInNote = 85,                  // تلقيت إشارة في ملاحظة
        ReturnWholeCompilation = 86,           // إعادة كامل المدونة
        DeleteCompilation = 87                 // حذف المدونة
    }

    public enum CardType
    {
        Studies = 1,           // [كارت_الدراسات]
        Shares = 2,            // [كارت_المشاركات]
        ArchiveDocument = 3,   // [كارت_الوثائق]
        Tasks = 4,             // [كارت_المهام]
        Pleas = 5,             // [كارت_الدفوع]
        Precedents = 6,        // [كارت_الأسانيد]
        Leaves = 7,            // [كارت_الإجازات]
        Requests = 8,          // [كارت_الطلبات]
        Litigation = 9,        // [كارت_إدارة_التقاضي]
        JudgmentsClassification = 10 // [كارت_إدارة_تصنيف_الأحكام_ونشرها]
    }

    public enum ChatMessageRole
    {
        User = 1,
        Assistant = 2
    }

    public enum ChatMessageStatus
    {
        Pending = 0,   // sent to the chatbot, no answer yet
        Success = 1,
        Failed = 2     // can be retried
    }

    public enum ChatAttachmentType
    {
        File = 1,
        Audio = 2
    }

    public enum ChatTitleSource
    {
        Fallback = 0,  // taken from the first question until the chatbot names the conversation
        Ai = 1,        // conversation_name returned by the chatbot
        User = 2       // renamed by the user, never overwritten
    }

}