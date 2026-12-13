using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QuizesApi.Models;

public partial class ElsewedySchoolSysDbDevContext : DbContext
{
    public ElsewedySchoolSysDbDevContext(DbContextOptions<ElsewedySchoolSysDbDevContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AbsenceRecord> AbsenceRecords { get; set; }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<AccountInfo> AccountInfos { get; set; }

    public virtual DbSet<AccountRole> AccountRoles { get; set; }

    public virtual DbSet<Achievement> Achievements { get; set; }

    public virtual DbSet<AdmissionProfile> AdmissionProfiles { get; set; }

    public virtual DbSet<AdmissionQuizMath> AdmissionQuizMaths { get; set; }

    public virtual DbSet<Application> Applications { get; set; }

    public virtual DbSet<AttendanceRecord> AttendanceRecords { get; set; }

    public virtual DbSet<BehaviorNote> BehaviorNotes { get; set; }

    public virtual DbSet<Candidate> Candidates { get; set; }

    public virtual DbSet<CapstoneSupervisorExtension> CapstoneSupervisorExtensions { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseMaterial> CourseMaterials { get; set; }

    public virtual DbSet<CourseRound> CourseRounds { get; set; }

    public virtual DbSet<CourseRoundInstructor> CourseRoundInstructors { get; set; }

    public virtual DbSet<CriterionScoreBand> CriterionScoreBands { get; set; }

    public virtual DbSet<Dish> Dishes { get; set; }

    public virtual DbSet<DishOption> DishOptions { get; set; }

    public virtual DbSet<DishOptionGroup> DishOptionGroups { get; set; }

    public virtual DbSet<EducationalLevel> EducationalLevels { get; set; }

    public virtual DbSet<Election> Elections { get; set; }

    public virtual DbSet<EmailSetting> EmailSettings { get; set; }

    public virtual DbSet<EmploymentRequest> EmploymentRequests { get; set; }

    public virtual DbSet<ExamDetail> ExamDetails { get; set; }

    public virtual DbSet<ExamQuestion> ExamQuestions { get; set; }

    public virtual DbSet<ExamQuestionBank> ExamQuestionBanks { get; set; }

    public virtual DbSet<ExamQuestionMath> ExamQuestionMaths { get; set; }

    public virtual DbSet<ExternalStudent> ExternalStudents { get; set; }

    public virtual DbSet<Gender> Genders { get; set; }

    public virtual DbSet<Governorate> Governorates { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<HubSetting> HubSettings { get; set; }

    public virtual DbSet<InterviewScore> InterviewScores { get; set; }

    public virtual DbSet<Junior> Juniors { get; set; }

    public virtual DbSet<Level> Levels { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<OrderItemOption> OrderItemOptions { get; set; }

    public virtual DbSet<OrderPayment> OrderPayments { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<PaymentMethod> PaymentMethods { get; set; }

    public virtual DbSet<Phase> Phases { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectInterview> ProjectInterviews { get; set; }

    public virtual DbSet<ProjectInterviewAudit> ProjectInterviewAudits { get; set; }

    public virtual DbSet<ProjectInterviewCriterionScore> ProjectInterviewCriterionScores { get; set; }

    public virtual DbSet<ProjectJudgingProfile> ProjectJudgingProfiles { get; set; }

    public virtual DbSet<ProjectType> ProjectTypes { get; set; }

    public virtual DbSet<QuestionBank> QuestionBanks { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<ReportSpecialist> ReportSpecialists { get; set; }

    public virtual DbSet<ReviewerSupervisorClassAssignment> ReviewerSupervisorClassAssignments { get; set; }

    public virtual DbSet<ReviewerSupervisorExtension> ReviewerSupervisorExtensions { get; set; }

    public virtual DbSet<RewardLog> RewardLogs { get; set; }

    public virtual DbSet<RewardSetting> RewardSettings { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Scholarship> Scholarships { get; set; }

    public virtual DbSet<ScoringCriterion> ScoringCriteria { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<Section1> Sections1 { get; set; }

    public virtual DbSet<Senior> Seniors { get; set; }

    public virtual DbSet<Session> Sessions { get; set; }

    public virtual DbSet<StaffExtension> StaffExtensions { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<StudentExamAnswer> StudentExamAnswers { get; set; }

    public virtual DbSet<StudentExamAnswerTmmp> StudentExamAnswerTmmps { get; set; }

    public virtual DbSet<StudentExamResult> StudentExamResults { get; set; }

    public virtual DbSet<StudentExtension> StudentExtensions { get; set; }

    public virtual DbSet<StudentProfile> StudentProfiles { get; set; }

    public virtual DbSet<StudentProfileSelected> StudentProfileSelecteds { get; set; }

    public virtual DbSet<StudentProfileTobeDeleted> StudentProfileTobeDeleteds { get; set; }

    public virtual DbSet<StudentTask> StudentTasks { get; set; }

    public virtual DbSet<SubordinateTicket> SubordinateTickets { get; set; }

    public virtual DbSet<SuperAdminExtension> SuperAdminExtensions { get; set; }

    public virtual DbSet<TaskSubmission> TaskSubmissions { get; set; }

    public virtual DbSet<TblAbsencetype> TblAbsencetypes { get; set; }

    public virtual DbSet<TblBusinessEntity> TblBusinessEntities { get; set; }

    public virtual DbSet<TblClass> TblClasses { get; set; }

    public virtual DbSet<TblMedium> TblMedia { get; set; }

    public virtual DbSet<TblTask> TblTasks { get; set; }

    public virtual DbSet<TblTransaction> TblTransactions { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<TeamMember> TeamMembers { get; set; }

    public virtual DbSet<TicketType> TicketTypes { get; set; }

    public virtual DbSet<TranscationType> TranscationTypes { get; set; }

    public virtual DbSet<Vote> Votes { get; set; }

    public virtual DbSet<VwAdmissionResult> VwAdmissionResults { get; set; }

    public virtual DbSet<VwTrialGrade> VwTrialGrades { get; set; }

    public virtual DbSet<Week> Weeks { get; set; }

    public virtual DbSet<Wheeler> Wheelers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Arabic_100_CI_AI");

        modelBuilder.Entity<AbsenceRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AbsenceR__3214EC0794E16F35");

            entity.Property(e => e.DateOfAbsence).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.LectuerId).HasColumnName("lectuerID");
            entity.Property(e => e.SessionId).HasColumnName("SessionID");
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("Account");

            entity.HasIndex(e => e.Email, "UQ__Account__A9D10534CCE8DFA0").IsUnique();

            entity.HasIndex(e => e.NationalId, "UQ__Account__E9AA32FA70EBBAC3").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Created_at");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullNameAr).HasColumnName("FullNameAR");
            entity.Property(e => e.FullNameEn).HasColumnName("FullNameEN");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NationalId).HasMaxLength(50);
            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Status).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Account_Status");
        });

        modelBuilder.Entity<AccountInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PrimaryKey_Account");

            entity.ToTable("Account_Info");

            entity.HasIndex(e => e.NationalId, "UQ__Account___E9AA32FA8C3F47C9").IsUnique();

            entity.Property(e => e.City).IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Created_at");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullNameAr).HasColumnName("FullNameAR");
            entity.Property(e => e.FullNameEn).HasColumnName("FullNameEN");
            entity.Property(e => e.GovernoratesId).HasColumnName("governoratesID");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NationalId).HasMaxLength(50);
            entity.Property(e => e.StatusId).HasDefaultValue(1L);
        });

        modelBuilder.Entity<AccountRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_AccountRoles_Account");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AccountId).HasColumnName("AccountID");
            entity.Property(e => e.RoleId).HasColumnName("RoleID");

            entity.HasOne(d => d.Account).WithMany(p => p.AccountRoles)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_AccountRoles_Account");
        });

        modelBuilder.Entity<AdmissionProfile>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("AdmissionProfile");

            entity.Property(e => e.AccountId).ValueGeneratedNever();
            entity.Property(e => e.ArabicInterviewScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CreatedAt).HasColumnName("Created_At");
            entity.Property(e => e.EnglishInterviewScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.EnglishScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.HasIcdllicense).HasColumnName("HasICDLLicense");
            entity.Property(e => e.MathInterviewScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.MathScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.MinistryExamPercentage).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ParentPhoneNumber).HasMaxLength(20);
            entity.Property(e => e.SoftwareInterviewScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.StatusId).HasDefaultValue(1L);
            entity.Property(e => e.StudentCode).HasMaxLength(6);
            entity.Property(e => e.ThirdPrepScore).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Account).WithOne(p => p.AdmissionProfile)
                .HasForeignKey<AdmissionProfile>(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AdmissionProfile_Account");

            entity.HasOne(d => d.Status).WithMany(p => p.AdmissionProfiles)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AdmissionProfile_Status");
        });

        modelBuilder.Entity<AdmissionQuizMath>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AdmissionQuiz_MATH");

            entity.Property(e => e.A)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("a");
            entity.Property(e => e.Answer)
                .HasMaxLength(4000)
                .IsUnicode(false);
            entity.Property(e => e.B)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("b");
            entity.Property(e => e.C)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("c");
            entity.Property(e => e.CorrectAnswerTxt)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("CorrectAnswer_Txt");
            entity.Property(e => e.D)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("d");
            entity.Property(e => e.Question)
                .HasMaxLength(4000)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Applicat__3214EC0714A385CA");

            entity.ToTable("Application");

            entity.Property(e => e.ApplicationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Account).WithMany(p => p.Applications)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Application_Account");

            entity.HasOne(d => d.CourseRound).WithMany(p => p.Applications)
                .HasForeignKey(d => d.CourseRoundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Application_CourseRound");
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Attendan__3214EC0723E966C3");

            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.HasOne(d => d.AttendanceType).WithMany(p => p.AttendanceRecords).HasForeignKey(d => d.AttendanceTypeId);

            entity.HasOne(d => d.Student).WithMany(p => p.AttendanceRecords)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AttendanceRecords_Account");
        });

        modelBuilder.Entity<BehaviorNote>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Behavior__3214EC07452FA35F");

            entity.Property(e => e.Gen).HasColumnName("gen");
            entity.Property(e => e.ImageUrl).HasMaxLength(255);
            entity.Property(e => e.NoteType).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.AttendanceRecord).WithMany(p => p.BehaviorNotes)
                .HasForeignKey(d => d.AttendanceRecordId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BehaviorNotes_AttendanceRecords");
        });

        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.ToTable("Candidate", "SUE");

            entity.HasIndex(e => e.PhaseId, "IX_Candidate_PhaseId");

            entity.HasIndex(e => new { e.AccountId, e.PhaseId }, "UQ_Candidate_Account_Phase")
                .IsUnique()
                .HasFilter("([AccountId] IS NOT NULL AND [PhaseId] IS NOT NULL)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsWinner).HasDefaultValue(false);
            entity.Property(e => e.Status)
                .HasMaxLength(15)
                .HasDefaultValue("Active");

            entity.HasOne(d => d.Account).WithMany(p => p.Candidates)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_Candidate_Account");

            entity.HasOne(d => d.Phase).WithMany(p => p.Candidates)
                .HasForeignKey(d => d.PhaseId)
                .HasConstraintName("FK_Candidate_Phase");
        });

        modelBuilder.Entity<CapstoneSupervisorExtension>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("CapstoneSupervisorExtension");

            entity.Property(e => e.AccountId).ValueGeneratedNever();
            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Account).WithOne(p => p.CapstoneSupervisorExtension)
                .HasForeignKey<CapstoneSupervisorExtension>(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CapstoneSupervisorExtension_Account");

            entity.HasOne(d => d.Status).WithMany(p => p.CapstoneSupervisorExtensions)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CapstoneSupervisorExtension_Status");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Category", "Restaurant");

            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.NameAr)
                .HasMaxLength(150)
                .HasColumnName("NameAR");
            entity.Property(e => e.NameEn)
                .HasMaxLength(150)
                .HasColumnName("NameEN");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Course_DDD");

            entity.ToTable("Course");

            entity.Property(e => e.GradeId).HasColumnName("GradeID");
        });

        modelBuilder.Entity<CourseMaterial>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CourseMaterial");

            entity.Property(e => e.CourseRoundId).HasColumnName("CourseRoundID");
            entity.Property(e => e.CreatedByAccountId).HasColumnName("Created_byAccountID");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MaterialTypeStatusId).HasColumnName("MaterialTypeStatusID");
            entity.Property(e => e.MeetingId).HasColumnName("MeetingID");
            entity.Property(e => e.ParentMaterialId).HasColumnName("ParentMaterialID");
            entity.Property(e => e.Score).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.WeekId).HasColumnName("WeekID");
            entity.Property(e => e.ZoomCreationError).HasMaxLength(500);
            entity.Property(e => e.ZoomCreationStatus)
                .HasMaxLength(32)
                .HasDefaultValue("Created");

            entity.HasOne(d => d.CourseRound).WithMany()
                .HasForeignKey(d => d.CourseRoundId)
                .HasConstraintName("FK_CourseMaterial_CourseRound");
        });

        modelBuilder.Entity<CourseRound>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CourseRo__3214EC078A8EFBC6");

            entity.ToTable("CourseRound");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.RoundNumber).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.TrialStatusId).HasColumnName("TrialStatusID");

            entity.HasOne(d => d.Course).WithMany(p => p.CourseRounds)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourseRound_Course");
        });

        modelBuilder.Entity<CourseRoundInstructor>(entity =>
        {
            entity.ToTable("CourseRoundInstructor");

            entity.Property(e => e.AssignedDate).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.CourseRoundInstructorSubRoleStatusId).HasColumnName("CourseRoundInstructorSubRole_StatusID");

            entity.HasOne(d => d.CourseRound).WithMany(p => p.CourseRoundInstructors)
                .HasForeignKey(d => d.CourseRoundId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourseRoundInstructor_CourseRound");

            entity.HasOne(d => d.InstructorAccount).WithMany(p => p.CourseRoundInstructors)
                .HasForeignKey(d => d.InstructorAccountId)
                .HasConstraintName("FK_CourseRoundInstructor_Instructor");
        });

        modelBuilder.Entity<CriterionScoreBand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_IGS_CriterionScoreBand");

            entity.ToTable("CriterionScoreBand", "IGS");

            entity.HasIndex(e => new { e.CriterionId, e.LevelCode }, "UQ_IGS_CriterionScoreBand_CriterionLevel").IsUnique();

            entity.HasIndex(e => new { e.CriterionId, e.SortOrder }, "UQ_IGS_CriterionScoreBand_CriterionOrder").IsUnique();

            entity.Property(e => e.LevelCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.LevelNameAr)
                .HasMaxLength(50)
                .HasColumnName("LevelNameAR");
            entity.Property(e => e.LevelNameEn)
                .HasMaxLength(50)
                .HasColumnName("LevelNameEN");
            entity.Property(e => e.MaxScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.MinScore).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Criterion).WithMany(p => p.CriterionScoreBands)
                .HasForeignKey(d => d.CriterionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_CriterionScoreBand_Criterion");
        });

        modelBuilder.Entity<Dish>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Dish", "Restaurant");

            entity.HasIndex(e => new { e.CategoryId, e.IsActive, e.IsAvailable }, "IX_Dish_Category_Active_Available");

            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.DescriptionAr)
                .HasMaxLength(1000)
                .HasColumnName("DescriptionAR");
            entity.Property(e => e.DescriptionEn)
                .HasMaxLength(1000)
                .HasColumnName("DescriptionEN");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.NameAr)
                .HasMaxLength(200)
                .HasColumnName("NameAR");
            entity.Property(e => e.NameEn)
                .HasMaxLength(200)
                .HasColumnName("NameEN");
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<DishOption>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DishOption", "Restaurant");

            entity.HasIndex(e => new { e.DishOptionGroupId, e.IsActive }, "IX_DishOption_Group_Active");

            entity.Property(e => e.AdditionalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.NameAr)
                .HasMaxLength(150)
                .HasColumnName("NameAR");
            entity.Property(e => e.NameEn)
                .HasMaxLength(150)
                .HasColumnName("NameEN");
        });

        modelBuilder.Entity<DishOptionGroup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DishOptionGroup", "Restaurant");

            entity.HasIndex(e => e.DishId, "IX_DishOptionGroup_DishId");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.NameAr)
                .HasMaxLength(150)
                .HasColumnName("NameAR");
            entity.Property(e => e.NameEn)
                .HasMaxLength(150)
                .HasColumnName("NameEN");
        });

        modelBuilder.Entity<EducationalLevel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Educatio__3214EC07E48C5AB9");

            entity.ToTable("EducationalLevel");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Election>(entity =>
        {
            entity.ToTable("Election", "SUE");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(false);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.SchoolAnnounced).HasDefaultValue(false);
            entity.Property(e => e.SchoolRound).HasDefaultValue(1);
            entity.Property(e => e.SchoolStage)
                .HasMaxLength(30)
                .HasDefaultValue("NotStarted");
        });

        modelBuilder.Entity<EmploymentRequest>(entity =>
        {
            entity.Property(e => e.RequestDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Status).WithMany(p => p.EmploymentRequests)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmploymentRequests_Status");
        });

        modelBuilder.Entity<ExamDetail>(entity =>
        {
            entity.HasKey(e => e.ExamId).HasName("PK__Exam_Det__C782CA79487C7372");

            entity.ToTable("Exam_Details");

            entity.Property(e => e.ExamId).HasColumnName("Exam_ID");
            entity.Property(e => e.ClassId).HasColumnName("Class_ID");
            entity.Property(e => e.CreatedByAccId).HasColumnName("CreatedBy_AccID");
            entity.Property(e => e.ExamDescription).HasColumnName("Exam_Description");
            entity.Property(e => e.ExamSubject).HasColumnName("Exam_Subject");
            entity.Property(e => e.GradeId).HasColumnName("Grade_ID");
            entity.Property(e => e.SubjectId).HasColumnName("Subject_ID");
        });

        modelBuilder.Entity<ExamQuestion>(entity =>
        {
            entity.ToTable("ExamQuestion");
        });

        modelBuilder.Entity<ExamQuestionBank>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Exam_Que__3214EC275A2735A7");

            entity.ToTable("Exam_QuestionBank", tb => tb.HasComment("IN Exam Hub it links an Exam to its childern questions.\r\nIN Genz_coders it links a courseRound to its childern questions."));

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CourseRoundId).HasColumnName("CourseRound_ID");
            entity.Property(e => e.ExamId).HasColumnName("Exam_ID");
            entity.Property(e => e.QuestionId).HasColumnName("Question_ID");
        });

        modelBuilder.Entity<ExamQuestionMath>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ExamQuestion_Math");

            entity.Property(e => e.CorrectAnswer)
                .HasMaxLength(255)
                .HasColumnName("Correct Answer");
            entity.Property(e => e.CorrectAnswerTxt).HasColumnName("CorrectAnswer_Txt");
            entity.Property(e => e.OptionA).HasColumnName("Option A");
            entity.Property(e => e.OptionB).HasColumnName("Option B");
            entity.Property(e => e.OptionC).HasColumnName("Option C");
            entity.Property(e => e.OptionD).HasColumnName("Option D");
            entity.Property(e => e.SectionId).HasColumnName("SectionID");
        });

        modelBuilder.Entity<ExternalStudent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__External__3214EC07E4EA0B8C");

            entity.ToTable("ExternalStudent");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Dob).HasColumnName("DOB");
            entity.Property(e => e.RegistrationDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Gender>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Gender__3214EC07A5E702E0");

            entity.ToTable("Gender");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Governorate>(entity =>
        {
            entity.ToTable("governorates");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GovernorateNameAr).HasColumnName("governorate_name_ar");
            entity.Property(e => e.GovernorateNameEn).HasColumnName("governorate_name_en");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.ToTable("Grade");

            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.AdminAccount).WithMany(p => p.Grades)
                .HasForeignKey(d => d.AdminAccountId)
                .HasConstraintName("FK_Grade_AdminAccount");

            entity.HasOne(d => d.Status).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Grade_Status");
        });

        modelBuilder.Entity<HubSetting>(entity =>
        {
            entity.ToTable("HUB_Settings");

            entity.HasIndex(e => e.SettingStatusId, "UX_HUB_Settings_OneActive")
                .IsUnique()
                .HasFilter("([Setting_StatusID]=(1))");

            entity.HasIndex(e => e.VersionNumber, "UX_HUB_Settings_VersionNumber").IsUnique();

            entity.Property(e => e.ArabicWeight).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.EnglishWeight).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.InterviewWeight).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.IqWeight).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.MathWeight).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.MinistryExamWeight).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.PreparatoryCertificateWeight).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.SchoolExamWeight).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.SettingStatusId).HasColumnName("Setting_StatusID");
            entity.Property(e => e.SoftwareWeight).HasColumnType("decimal(6, 2)");
        });

        modelBuilder.Entity<InterviewScore>(entity =>
        {
            entity.ToTable("InterviewScore");

            entity.Property(e => e.Score).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Account).WithMany(p => p.InterviewScoreAccounts)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_InterviewScore_Student_Account");

            entity.HasOne(d => d.Interviewer).WithMany(p => p.InterviewScoreInterviewers)
                .HasForeignKey(d => d.InterviewerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InterviewScore_Admin_Account");
        });

        modelBuilder.Entity<Junior>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.F10).HasMaxLength(255);
            entity.Property(e => e.FullNameAr)
                .HasMaxLength(255)
                .HasColumnName("FullNameAR");
            entity.Property(e => e.FullNameEn)
                .HasMaxLength(255)
                .HasColumnName("FullNameEN");
            entity.Property(e => e.NationalId).HasColumnName("NationalID");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(255)
                .HasColumnName("PhoneNumber ");
            entity.Property(e => e._).HasColumnName("#");
        });

        modelBuilder.Entity<Level>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Level__3214EC0708A61CF3");

            entity.ToTable("Level");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.ToTable("Login");

            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Account).WithMany(p => p.Logins)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Login_Account");

            entity.HasOne(d => d.Status).WithMany(p => p.Logins)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Login_Status");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Notifica__3214EC278015B410");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ReadStatusId)
                .HasDefaultValue(0L)
                .HasColumnName("Read_statusID");

            entity.HasOne(d => d.Account).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_Notifications_Account");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Order", "Restaurant");

            entity.HasIndex(e => new { e.CustomerAccountId, e.CreatedAt }, "IX_Order_Customer_CreatedAt").IsDescending(false, true);

            entity.HasIndex(e => new { e.AssignedKitchenAccountId, e.StatusId }, "IX_Order_Kitchen_Status");

            entity.HasIndex(e => new { e.StatusId, e.CreatedAt }, "IX_Order_Status_CreatedAt").IsDescending(false, true);

            entity.Property(e => e.CompletedAt).HasPrecision(0);
            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.OrderNumber).HasMaxLength(30);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("OrderItem", "Restaurant");

            entity.HasIndex(e => e.OrderId, "IX_OrderItem_OrderId");

            entity.Property(e => e.DishName).HasMaxLength(200);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<OrderItemOption>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("OrderItemOption", "Restaurant");

            entity.HasIndex(e => e.OrderItemId, "IX_OrderItemOption_OrderItemId");

            entity.Property(e => e.AdditionalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.OptionName).HasMaxLength(150);
        });

        modelBuilder.Entity<OrderPayment>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("OrderPayment", "Restaurant");

            entity.HasIndex(e => e.OrderId, "IX_OrderPayment_OrderId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasPrecision(0);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.PaidAt).HasPrecision(0);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.TransactionReference).HasMaxLength(200);
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("OrderStatus", "Restaurant");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.NameAr)
                .HasMaxLength(50)
                .HasColumnName("NameAR");
            entity.Property(e => e.NameEn)
                .HasMaxLength(50)
                .HasColumnName("NameEN");
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PaymentMethod", "Restaurant");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.NameAr)
                .HasMaxLength(100)
                .HasColumnName("NameAR");
            entity.Property(e => e.NameEn)
                .HasMaxLength(100)
                .HasColumnName("NameEN");
        });

        modelBuilder.Entity<Phase>(entity =>
        {
            entity.ToTable("Phase", "SUE");

            entity.HasIndex(e => new { e.ClassId, e.CommitteeId }, "IX_Phase_Class_Committee");

            entity.HasIndex(e => new { e.ElectionId, e.CommitteeId }, "IX_Phase_Election_Committee");

            entity.Property(e => e.RoundNo).HasDefaultValue(1);

            entity.HasOne(d => d.Class).WithMany(p => p.Phases)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_Phase_Class");

            entity.HasOne(d => d.Committee).WithMany(p => p.PhaseCommittees)
                .HasForeignKey(d => d.CommitteeId)
                .HasConstraintName("FK_Phase_Committee");

            entity.HasOne(d => d.Election).WithMany(p => p.Phases)
                .HasForeignKey(d => d.ElectionId)
                .HasConstraintName("FK_Phase_Election");

            entity.HasOne(d => d.Status).WithMany(p => p.PhaseStatuses)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("FK_Phase_Status");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("Project");

            entity.Property(e => e.CompanyName).HasDefaultValue("ELSEWEDY");
            entity.Property(e => e.DateOfCreation).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.NameAr).HasColumnName("NameAR");
            entity.Property(e => e.NameEn).HasColumnName("NameEN");
            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Status).WithMany(p => p.Projects)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Project_Status");

            entity.HasOne(d => d.SupervisorAccount).WithMany(p => p.Projects)
                .HasForeignKey(d => d.SupervisorAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Project_SupervisorAccount");
        });

        modelBuilder.Entity<ProjectInterview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_IGS_ProjectInterview");

            entity.ToTable("ProjectInterview", "IGS");

            entity.HasIndex(e => new { e.InterviewerId, e.Status }, "IX_IGS_ProjectInterview_InterviewerStatus");

            entity.HasIndex(e => new { e.ProjectId, e.Status }, "IX_IGS_ProjectInterview_ProjectStatus");

            entity.HasIndex(e => new { e.Id, e.ProjectTypeId }, "UQ_IGS_ProjectInterview_IdType").IsUnique();

            entity.HasIndex(e => new { e.ProjectId, e.InterviewerId }, "UQ_IGS_ProjectInterview_ProjectInterviewer").IsUnique();

            entity.HasIndex(e => new { e.ProjectId, e.InterviewOrder }, "UQ_IGS_ProjectInterview_ProjectOrder").IsUnique();

            entity.Property(e => e.AssignedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.TotalScore).HasColumnType("decimal(6, 2)");

            entity.HasOne(d => d.CreatedByAccount).WithMany(p => p.ProjectInterviewCreatedByAccounts)
                .HasForeignKey(d => d.CreatedByAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_ProjectInterview_CreatedBy");

            entity.HasOne(d => d.Interviewer).WithMany(p => p.ProjectInterviewInterviewers)
                .HasForeignKey(d => d.InterviewerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_ProjectInterview_Interviewer");

            entity.HasOne(d => d.ProjectJudgingProfile).WithMany(p => p.ProjectInterviews)
                .HasPrincipalKey(p => new { p.ProjectId, p.ProjectTypeId })
                .HasForeignKey(d => new { d.ProjectId, d.ProjectTypeId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_ProjectInterview_Profile");
        });

        modelBuilder.Entity<ProjectInterviewAudit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_IGS_ProjectInterviewAudit");

            entity.ToTable("ProjectInterviewAudit", "IGS");

            entity.HasIndex(e => new { e.ActorAccountId, e.OccurredAt }, "IX_IGS_ProjectInterviewAudit_ActorOccurredAt").IsDescending(false, true);

            entity.HasIndex(e => new { e.ProjectInterviewId, e.OccurredAt }, "IX_IGS_ProjectInterviewAudit_InterviewOccurredAt").IsDescending(false, true);

            entity.Property(e => e.ActionCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.OccurredAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.ActorAccount).WithMany(p => p.ProjectInterviewAudits)
                .HasForeignKey(d => d.ActorAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_ProjectInterviewAudit_Actor");

            entity.HasOne(d => d.ProjectInterview).WithMany(p => p.ProjectInterviewAudits)
                .HasForeignKey(d => d.ProjectInterviewId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_ProjectInterviewAudit_Interview");
        });

        modelBuilder.Entity<ProjectInterviewCriterionScore>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_IGS_ProjectInterviewCriterionScore");

            entity.ToTable("ProjectInterviewCriterionScore", "IGS");

            entity.HasIndex(e => e.ProjectInterviewId, "IX_IGS_ProjectInterviewCriterionScore_Interview");

            entity.HasIndex(e => new { e.ProjectInterviewId, e.CriterionId }, "UQ_IGS_ProjectInterviewCriterionScore_InterviewCriterion").IsUnique();

            entity.Property(e => e.CriterionMaxScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Score).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ScoredAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.ProjectInterview).WithMany(p => p.ProjectInterviewCriterionScores)
                .HasPrincipalKey(p => new { p.Id, p.ProjectTypeId })
                .HasForeignKey(d => new { d.ProjectInterviewId, d.ProjectTypeId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_ProjectInterviewCriterionScore_InterviewType");

            entity.HasOne(d => d.ScoringCriterion).WithMany(p => p.ProjectInterviewCriterionScores)
                .HasPrincipalKey(p => new { p.Id, p.ProjectTypeId, p.MaxScore })
                .HasForeignKey(d => new { d.CriterionId, d.ProjectTypeId, d.CriterionMaxScore })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_ProjectInterviewCriterionScore_CriterionTypeMax");
        });

        modelBuilder.Entity<ProjectJudgingProfile>(entity =>
        {
            entity.HasKey(e => e.ProjectId).HasName("PK_IGS_ProjectJudgingProfile");

            entity.ToTable("ProjectJudgingProfile", "IGS");

            entity.HasIndex(e => new { e.ProjectId, e.ProjectTypeId }, "UQ_IGS_ProjectJudgingProfile_ProjectType").IsUnique();

            entity.HasIndex(e => e.ProjectCode, "UX_IGS_ProjectJudgingProfile_ProjectCode")
                .IsUnique()
                .HasFilter("([ProjectCode] IS NOT NULL)");

            entity.Property(e => e.ProjectId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ProjectCode).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByAccount).WithMany(p => p.ProjectJudgingProfiles)
                .HasForeignKey(d => d.CreatedByAccountId)
                .HasConstraintName("FK_IGS_ProjectJudgingProfile_CreatedBy");

            entity.HasOne(d => d.Project).WithOne(p => p.ProjectJudgingProfile)
                .HasForeignKey<ProjectJudgingProfile>(d => d.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_ProjectJudgingProfile_Project");

            entity.HasOne(d => d.ProjectType).WithMany(p => p.ProjectJudgingProfiles)
                .HasForeignKey(d => d.ProjectTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_ProjectJudgingProfile_ProjectType");
        });

        modelBuilder.Entity<ProjectType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_IGS_ProjectType");

            entity.ToTable("ProjectType", "IGS");

            entity.HasIndex(e => e.Code, "UQ_IGS_ProjectType_Code").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NameAr)
                .HasMaxLength(100)
                .HasColumnName("NameAR");
            entity.Property(e => e.NameEn)
                .HasMaxLength(100)
                .HasColumnName("NameEN");
        });

        modelBuilder.Entity<QuestionBank>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Question__B0B2E4C67AD53AAB");

            entity.ToTable("Question_Bank");

            entity.Property(e => e.QuestionId).HasColumnName("Question_ID");
            entity.Property(e => e.GradeId).HasColumnName("Grade_ID");
            entity.Property(e => e.Mark).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.QuestionSubject).HasColumnName("Question_Subject");
            entity.Property(e => e.QuestionTitle).HasColumnName("Question_Title");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.ToTable("Report");

            entity.Property(e => e.ReviewerId).HasColumnName("Reviewer_ID");
            entity.Property(e => e.StatusId).HasDefaultValue(1L);
            entity.Property(e => e.SubmissionDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Status).WithMany(p => p.Reports)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Report_Status");

            entity.HasOne(d => d.SubmitterAccount).WithMany(p => p.Reports)
                .HasForeignKey(d => d.SubmitterAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Report_SubmitterAccount");
        });

        modelBuilder.Entity<ReportSpecialist>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ReportSp__3214EC077E928D74");

            entity.ToTable("ReportSpecialist");

            entity.Property(e => e.DateReport)
                .HasColumnType("datetime")
                .HasColumnName("date_report");

            entity.HasOne(d => d.Status).WithMany(p => p.ReportSpecialists)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportSpecialist_Status");
        });

        modelBuilder.Entity<ReviewerSupervisorClassAssignment>(entity =>
        {
            entity.HasKey(e => new { e.AccountId, e.ClassId });

            entity.ToTable("ReviewerSupervisorClassAssignment");

            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Account).WithMany(p => p.ReviewerSupervisorClassAssignments)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_RSCA_Account");

            entity.HasOne(d => d.Class).WithMany(p => p.ReviewerSupervisorClassAssignments)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_RSCA_Class");

            entity.HasOne(d => d.Status).WithMany(p => p.ReviewerSupervisorClassAssignments)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RSCA_Status");
        });

        modelBuilder.Entity<ReviewerSupervisorExtension>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("ReviewerSupervisorExtension");

            entity.Property(e => e.AccountId).ValueGeneratedNever();
            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Account).WithOne(p => p.ReviewerSupervisorExtension)
                .HasForeignKey<ReviewerSupervisorExtension>(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReviewerSupervisorExtension_Account");

            entity.HasOne(d => d.Status).WithMany(p => p.ReviewerSupervisorExtensions)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReviewerSupervisorExtension_Status");
        });

        modelBuilder.Entity<RewardLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RewardLo__3214EC0779E52D01");

            entity.Property(e => e.AssignedByAccId).HasColumnName("AssignedBy_AccId");
            entity.Property(e => e.AssignedToAccId).HasColumnName("AssignedTo_AccId");
            entity.Property(e => e.LogDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<RewardSetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RewardSe__3214EC07839F5537");

            entity.ToTable("RewardSetting");

            entity.Property(e => e.RewardTitle).HasMaxLength(255);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.RoleName, "NonClusteredIndex-20250911-154853");

            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Scholarship>(entity =>
        {
            entity.ToTable("Scholarship");

            entity.Property(e => e.Amount).HasColumnType("money");
            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Status).WithMany(p => p.Scholarships)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Scholarship_Status");
        });

        modelBuilder.Entity<ScoringCriterion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_IGS_ScoringCriterion");

            entity.ToTable("ScoringCriterion", "IGS");

            entity.HasIndex(e => new { e.Id, e.ProjectTypeId, e.MaxScore }, "UQ_IGS_ScoringCriterion_IdTypeMax").IsUnique();

            entity.HasIndex(e => new { e.ProjectTypeId, e.CriterionCode }, "UQ_IGS_ScoringCriterion_TypeCode").IsUnique();

            entity.HasIndex(e => new { e.ProjectTypeId, e.SortOrder }, "UQ_IGS_ScoringCriterion_TypeOrder").IsUnique();

            entity.Property(e => e.CriterionCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.DescriptionAr).HasColumnName("DescriptionAR");
            entity.Property(e => e.DescriptionEn).HasColumnName("DescriptionEN");
            entity.Property(e => e.MaxScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.NameAr)
                .HasMaxLength(200)
                .HasColumnName("NameAR");
            entity.Property(e => e.NameEn)
                .HasMaxLength(200)
                .HasColumnName("NameEN");

            entity.HasOne(d => d.ProjectType).WithMany(p => p.ScoringCriteria)
                .HasForeignKey(d => d.ProjectTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IGS_ScoringCriterion_ProjectType");
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.ToTable("Section");

            entity.HasIndex(e => e.SectionName, "UQ_Section_SectionName").IsUnique();

            entity.Property(e => e.SectionName).HasMaxLength(100);
        });

        modelBuilder.Entity<Section1>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Sections__3214EC07A8972378");

            entity.ToTable("Sections");

            entity.HasIndex(e => e.DepartmentStatusId, "IX_Sections_Department_StatusId");

            entity.HasIndex(e => e.ParentSectionId, "IX_Sections_ParentSectionId");

            entity.HasIndex(e => new { e.ParentSectionId, e.DisplayOrder }, "IX_Sections_Parent_DisplayOrder");

            entity.HasIndex(e => e.SectionTypeStatusId, "IX_Sections_SectionType_StatusId");

            entity.HasIndex(e => new { e.StatusId, e.PublishStatusId }, "IX_Sections_Status_Publish");

            entity.HasIndex(e => e.VersionOfSectionId, "IX_Sections_VersionOfSectionId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.DepartmentStatusId).HasColumnName("Department_StatusId");
            entity.Property(e => e.DisplayOrder).HasDefaultValue(0);
            entity.Property(e => e.PublishStatusId).HasColumnName("Publish_StatusId");
            entity.Property(e => e.SectionTypeStatusId).HasColumnName("SectionType_StatusId");
            entity.Property(e => e.ShowInNavigation).HasDefaultValue(false);
            entity.Property(e => e.Slug).HasMaxLength(200);
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<Senior>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullNameAr)
                .HasMaxLength(255)
                .HasColumnName("FullNameAR");
            entity.Property(e => e.FullNameEn)
                .HasMaxLength(255)
                .HasColumnName("FullNameEN");
            entity.Property(e => e.NationalId).HasColumnName("NationalID");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(255)
                .HasColumnName("PhoneNumber ");
            entity.Property(e => e._).HasColumnName("#");
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.ToTable("Session");

            entity.Property(e => e.StatusId).HasDefaultValue(1L);
        });

        modelBuilder.Entity<StaffExtension>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StaffExt__3214EC074D07F4B3");

            entity.ToTable("StaffExtension");

            entity.Property(e => e.DepartmentStatusId)
                .HasDefaultValue(113L)
                .HasColumnName("Department_StatusId");
            entity.Property(e => e.FingerPrintUserId).HasColumnName("FingerPrintUserID");
            entity.Property(e => e.Macaddress).HasColumnName("MACAddress");
            entity.Property(e => e.StatusId).HasDefaultValue(1L);
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.ToTable("Status");
        });

        modelBuilder.Entity<StudentExamAnswer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_StudentExamAnswer_PK");

            entity.ToTable("StudentExamAnswer");

            entity.Property(e => e.ExamDetailsId).HasColumnName("ExamDetailsID");

            entity.HasOne(d => d.Account).WithMany(p => p.StudentExamAnswers)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_StudentExamAnswer_Account_FK");
        });

        modelBuilder.Entity<StudentExamAnswerTmmp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_StudentExamAnswer");

            entity.ToTable("StudentExamAnswer_Tmmp");

            entity.HasIndex(e => new { e.AccountId, e.ExamId }, "UQ_StudentExamAnswer_AccountExam").IsUnique();

            entity.HasIndex(e => new { e.AccountId, e.ExamDetailsId, e.QuestionbankId }, "UQ_StudentExamAnswer_AccountExamQuestion")
                .IsUnique()
                .HasFilter("([ExamDetailsID] IS NOT NULL AND [QuestionbankId] IS NOT NULL)");

            entity.Property(e => e.ExamDetailsId).HasColumnName("ExamDetailsID");

            entity.HasOne(d => d.Account).WithMany(p => p.StudentExamAnswerTmmps)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_StudentExamAnswer_Account");
        });

        modelBuilder.Entity<StudentExamResult>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("StudentExamResult");

            entity.Property(e => e.AccountId).ValueGeneratedNever();
            entity.Property(e => e.ExamIqscore).HasColumnName("ExamIQScore");

            entity.HasOne(d => d.Account).WithOne(p => p.StudentExamResult)
                .HasForeignKey<StudentExamResult>(d => d.AccountId)
                .HasConstraintName("FK_StudentExamResult_Account");
        });

        modelBuilder.Entity<StudentExtension>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("StudentExtension");

            entity.Property(e => e.AccountId).ValueGeneratedNever();
            entity.Property(e => e.Macaddress).HasColumnName("MACAddress");
            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Account).WithOne(p => p.StudentExtension)
                .HasForeignKey<StudentExtension>(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentExtension_Account");

            entity.HasOne(d => d.Status).WithMany(p => p.StudentExtensions)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentExtension_Status");
        });

        modelBuilder.Entity<StudentProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StudentP__3214EC07E0265BEB");

            entity.ToTable("StudentProfile");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Grade).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<StudentProfileSelected>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("StudentProfile_Selected");

            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.ClassName).HasMaxLength(10);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<StudentProfileTobeDeleted>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StudentP__3214EC07D31B0984");

            entity.ToTable("StudentProfile_tobeDeleted");

            entity.Property(e => e.BadNotesJson).HasMaxLength(1);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.GoodNotesJson).HasMaxLength(1);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<StudentTask>(entity =>
        {
            entity.ToTable("StudentTask");

            entity.Property(e => e.CompletedAt).HasColumnType("datetime");
            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Status).WithMany(p => p.StudentTasks)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentTask_Status");

            entity.HasOne(d => d.StudentAccount).WithMany(p => p.StudentTasks)
                .HasForeignKey(d => d.StudentAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentTask_StudentAccount");

            entity.HasOne(d => d.Task).WithMany(p => p.StudentTasks)
                .HasForeignKey(d => d.TaskId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentTask_Task");
        });

        modelBuilder.Entity<SubordinateTicket>(entity =>
        {
            entity.ToTable("SubordinateTicket");

            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Status).WithMany(p => p.SubordinateTickets)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SubordinateTicket_Status");

            entity.HasOne(d => d.SupervisorAccount).WithMany(p => p.SubordinateTickets)
                .HasForeignKey(d => d.SupervisorAccountId)
                .HasConstraintName("FK_SubordinateTicket_SupervisorAccount");

            entity.HasOne(d => d.TicketType).WithMany(p => p.SubordinateTickets)
                .HasForeignKey(d => d.TicketTypeId)
                .HasConstraintName("FK_SubordinateTicket_TicketType");
        });

        modelBuilder.Entity<SuperAdminExtension>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("SuperAdminExtension");

            entity.Property(e => e.AccountId).ValueGeneratedNever();
            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Account).WithOne(p => p.SuperAdminExtension)
                .HasForeignKey<SuperAdminExtension>(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SuperAdminExtension_Account");

            entity.HasOne(d => d.Status).WithMany(p => p.SuperAdminExtensions)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SuperAdminExtension_Status");
        });

        modelBuilder.Entity<TaskSubmission>(entity =>
        {
            entity.HasKey(e => e.TaskSubmissionId).HasName("PK__TaskSubm__39F484D072E29E3A");

            entity.ToTable("TaskSubmission");

            entity.HasIndex(e => e.ResubmissionOperationId, "UX_TaskSubmission_ResubmissionOperationId")
                .IsUnique()
                .HasFilter("([ResubmissionOperationId] IS NOT NULL)");

            entity.Property(e => e.TaskSubmissionId).HasColumnName("TaskSubmission_ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Created_At");
            entity.Property(e => e.Glink)
                .HasMaxLength(255)
                .HasColumnName("GLink");
            entity.Property(e => e.GradeId).HasColumnName("Grade_ID");
            entity.Property(e => e.ResubmissionDeadline).HasColumnType("datetime");
            entity.Property(e => e.ReviewerId).HasColumnName("Reviewer_ID");
            entity.Property(e => e.StatusId)
                .HasDefaultValue(1L)
                .HasColumnName("Status_ID");
            entity.Property(e => e.TaskId).HasColumnName("Task_ID");
            entity.Property(e => e.TeamId).HasColumnName("Team_ID");
            entity.Property(e => e.TeamLeaderId).HasColumnName("TeamLeader_ID");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Updated_At");

            entity.HasOne(d => d.Grade).WithMany(p => p.TaskSubmissions)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_TaskSubmission_Grade");

            entity.HasOne(d => d.Task).WithMany(p => p.TaskSubmissions)
                .HasForeignKey(d => d.TaskId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TaskSubmission_Task");

            entity.HasOne(d => d.Team).WithMany(p => p.TaskSubmissions)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TaskSubmission_Team");

            entity.HasOne(d => d.TeamLeader).WithMany(p => p.TaskSubmissions)
                .HasForeignKey(d => d.TeamLeaderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TaskSubmission_TeamLeader");
        });

        modelBuilder.Entity<TblAbsencetype>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tbl_abse__3214EC074ECDEB05");

            entity.ToTable("tbl_absencetype");
        });

        modelBuilder.Entity<TblBusinessEntity>(entity =>
        {
            entity.ToTable("Tbl_BusinessEntity");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Url).HasColumnName("URL");
        });

        modelBuilder.Entity<TblClass>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_Class_Id");

            entity.ToTable("Tbl_Class");

            entity.Property(e => e.StatusId).HasDefaultValue(1L);
        });

        modelBuilder.Entity<TblMedium>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tbl_media");

            entity.HasIndex(e => e.MediaTypeStatusId, "IX_tbl_media_MediaType_StatusId");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.MediaTypeStatusId).HasColumnName("MediaType_StatusId");
            entity.Property(e => e.TableId).HasColumnName("Table_ID");
        });

        modelBuilder.Entity<TblTask>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Task");

            entity.ToTable("Tbl_Task");

            entity.HasIndex(e => new { e.ParentTaskId, e.TaskDeadline, e.TeamId, e.ClassId }, "UX_Tbl_Task_ResubmissionAttempt")
                .IsUnique()
                .HasFilter("([ParentTaskId] IS NOT NULL)");

            entity.Property(e => e.AssignedById).HasColumnName("AssignedByID");
            entity.Property(e => e.AssignedToId).HasColumnName("AssignedToID");
            entity.Property(e => e.ClassId).HasColumnName("Class_Id");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.StatusId).HasDefaultValue(1L);
            entity.Property(e => e.TaskDeadline).HasColumnType("datetime");
            entity.Property(e => e.TeamId).HasColumnName("Team_Id");
            entity.Property(e => e.WeekId).HasColumnName("WeekID");

            entity.HasOne(d => d.AdminAccount).WithMany(p => p.TblTasks)
                .HasForeignKey(d => d.AdminAccountId)
                .HasConstraintName("FK_Task_AdminAccount");

            entity.HasOne(d => d.Grade).WithMany(p => p.TblTasks)
                .HasForeignKey(d => d.GradeId)
                .HasConstraintName("FK_Task_Grade");

            entity.HasOne(d => d.ParentTask).WithMany(p => p.InverseParentTask)
                .HasForeignKey(d => d.ParentTaskId)
                .HasConstraintName("FK_Tbl_Task_ParentTask");

            entity.HasOne(d => d.Status).WithMany(p => p.TblTasks)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Task_Status");
        });

        modelBuilder.Entity<TblTransaction>(entity =>
        {
            entity.ToTable("Tbl_transaction");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.ToTable("Team");

            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Project).WithMany(p => p.Teams)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK_Team_Project");

            entity.HasOne(d => d.Status).WithMany(p => p.Teams)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Team_Status");

            entity.HasOne(d => d.SupervisorAccount).WithMany(p => p.TeamSupervisorAccounts)
                .HasForeignKey(d => d.SupervisorAccountId)
                .HasConstraintName("FK_Team_SupervisorAccount");

            entity.HasOne(d => d.TeamLeaderAccount).WithMany(p => p.TeamTeamLeaderAccounts)
                .HasForeignKey(d => d.TeamLeaderAccountId)
                .HasConstraintName("FK_Team_TeamLeaderAccount");
        });

        modelBuilder.Entity<TeamMember>(entity =>
        {
            entity.ToTable("TeamMember");

            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Status).WithMany(p => p.TeamMembers)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeamMember_Status");

            entity.HasOne(d => d.Team).WithMany(p => p.TeamMembers)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeamMember_Team");

            entity.HasOne(d => d.TeamMemberAccount).WithMany(p => p.TeamMembers)
                .HasForeignKey(d => d.TeamMemberAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TeamMember_TeamMemberAccount");
        });

        modelBuilder.Entity<TicketType>(entity =>
        {
            entity.ToTable("TicketType");

            entity.Property(e => e.StatusId).HasDefaultValue(1L);

            entity.HasOne(d => d.Status).WithMany(p => p.TicketTypes)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketType_Status");
        });

        modelBuilder.Entity<TranscationType>(entity =>
        {
            entity.Property(e => e.Unit).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Vote>(entity =>
        {
            entity.ToTable("Vote", "SUE");

            entity.HasIndex(e => e.CandidateId, "IX_Vote_CandidateId");

            entity.HasIndex(e => e.ClassId, "IX_Vote_ClassId");

            entity.HasIndex(e => e.PhaseId, "IX_Vote_PhaseId");

            entity.HasIndex(e => new { e.VoterId, e.PhaseId }, "UX_Vote_Voter_Phase")
                .IsUnique()
                .HasFilter("([VoterId] IS NOT NULL AND [PhaseId] IS NOT NULL)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Candidate).WithMany(p => p.Votes)
                .HasForeignKey(d => d.CandidateId)
                .HasConstraintName("FK_Vote_Candidate");

            entity.HasOne(d => d.Class).WithMany(p => p.Votes)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_Vote_Class");

            entity.HasOne(d => d.Phase).WithMany(p => p.Votes)
                .HasForeignKey(d => d.PhaseId)
                .HasConstraintName("FK_Vote_Phase");

            entity.HasOne(d => d.Voter).WithMany(p => p.Votes)
                .HasForeignKey(d => d.VoterId)
                .HasConstraintName("FK_Vote_Voter");
        });

        modelBuilder.Entity<VwAdmissionResult>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_AdmissionResult");

            entity.Property(e => e.City).HasColumnName("city");
            entity.Property(e => e.InterviewersAvgScores)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Interviewers_AVG_Scores%");
            entity.Property(e => e.InterviewersCount).HasColumnName("Interviewers_Count");
            entity.Property(e => e.InterviewersScores).HasMaxLength(4000);
            entity.Property(e => e.InterviewersSumScores)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Interviewers_SUM_Scores");
            entity.Property(e => e.MinistryExam)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("MinistryExam%");
            entity.Property(e => e.PrepFinal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Prep_Final%");
            entity.Property(e => e.PrepScores)
                .HasMaxLength(104)
                .IsUnicode(false)
                .HasColumnName("Prep_Scores");
            entity.Property(e => e.ResultAdmission1)
                .HasColumnType("decimal(6, 2)")
                .HasColumnName("ResultAdmission1%");
            entity.Property(e => e.ResultAdmission2)
                .HasColumnType("decimal(6, 2)")
                .HasColumnName("ResultAdmission2%");
            entity.Property(e => e.SchoolExamSectionCount).HasColumnName("SchoolExamSection_Count");
            entity.Property(e => e.SchoolExamSectionScores)
                .HasMaxLength(125)
                .IsUnicode(false);
            entity.Property(e => e.SchoolExamSectionScoresAvg)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("SchoolExamSection_Scores_AVG%");
            entity.Property(e => e.SchoolExamSectionSumScores).HasColumnName("SchoolExamSection_SUM_Scores");
            entity.Property(e => e.SocialId)
                .HasMaxLength(50)
                .HasColumnName("SocialID");
        });

        modelBuilder.Entity<VwTrialGrade>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Vw_TrialGrades");

            entity.Property(e => e.TrialGrade)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Week>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");

            entity.HasOne(d => d.CourseRound).WithMany()
                .HasForeignKey(d => d.CourseRoundId)
                .HasConstraintName("FK_Weeks_CourseRound");
        });

        modelBuilder.Entity<Wheeler>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WHEELERS");

            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullNameAr)
                .HasMaxLength(255)
                .HasColumnName("FullNameAR");
            entity.Property(e => e.FullNameEn)
                .HasMaxLength(255)
                .HasColumnName("FullNameEN");
            entity.Property(e => e.NationalId).HasColumnName("NationalID");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(255)
                .HasColumnName("PhoneNumber ");
            entity.Property(e => e._).HasColumnName("#");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
