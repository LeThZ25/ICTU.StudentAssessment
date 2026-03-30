using DevExpress.ExpressApp.EFCore.Updating;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using ICTU.StudentAssessment.Module.BusinessObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ICTU.StudentAssessment.Module.BusinessObjects
{
    /// <summary>
    /// EF Core DbContext for the Student Assessment system.
    /// Registers all entity types and configures relationships.
    /// </summary>
    public class StudentAssessmentEFCoreDbContext : DbContext
    {
        public StudentAssessmentEFCoreDbContext(DbContextOptions<StudentAssessmentEFCoreDbContext> options)
            : base(options) { }

        // Domain entities
        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<CourseAssignment> CourseAssignments { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<QuestionBank> QuestionBanks { get; set; }
        public DbSet<AssessmentQuestion> AssessmentQuestions { get; set; }
        public DbSet<AssessmentResult> AssessmentResults { get; set; }
        public DbSet<FileData> FileData { get; set; }

        // XAF Security entities
        public DbSet<PermissionPolicyRole> Roles { get; set; }
        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<ApplicationUserLoginInfo> UserLoginInfos { get; set; }
        public DbSet<PermissionPolicyTypePermissionObject> TypePermissionObjects { get; set; }
        public DbSet<PermissionPolicyNavigationPermissionObject> NavigationPermissionObjects { get; set; }
        public DbSet<PermissionPolicyObjectPermissionsObject> ObjectPermissionObjects { get; set; }
        public DbSet<PermissionPolicyMemberPermissionsObject> MemberPermissionObjects { get; set; }

        // XAF internal entities
        public DbSet<ModelDifference> ModelDifferences { get; set; }
        public DbSet<ModelDifferenceAspect> ModelDifferenceAspects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<DevExpress.Persistent.BaseImpl.EF.PermissionPolicy.PermissionPolicyUser>()
				.HasChangeTrackingStrategy(ChangeTrackingStrategy.ChangingAndChangedNotificationsWithOriginalValues);
			// Unique indexes
			modelBuilder.Entity<Lecturer>()
                .HasIndex(l => l.EmployeeCode).IsUnique();
            modelBuilder.Entity<Lecturer>()
                .HasIndex(l => l.Email).IsUnique();

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.StudentCode).IsUnique();

            modelBuilder.Entity<Course>()
                .HasIndex(c => c.CourseCode).IsUnique();

            // Lecturer relationships
            modelBuilder.Entity<CourseAssignment>()
                .HasOne(ca => ca.Lecturer)
                .WithMany(l => l.CourseAssignments)
                .HasForeignKey(ca => ca.LecturerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseAssignment>()
                .HasOne(ca => ca.Course)
                .WithMany(c => c.CourseAssignments)
                .HasForeignKey(ca => ca.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseAssignment>()
                .HasOne(ca => ca.Semester)
                .WithMany(s => s.CourseAssignments)
                .HasForeignKey(ca => ca.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Enrollment relationships
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Semester)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.SemesterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Assessment relationships
            modelBuilder.Entity<Assessment>()
                .HasOne(a => a.Course)
                .WithMany(c => c.Assessments)
                .HasForeignKey(a => a.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Assessment>()
                .HasOne(a => a.Lecturer)
                .WithMany(l => l.Assessments)
                .HasForeignKey(a => a.LecturerId)
                .OnDelete(DeleteBehavior.Restrict);

            // QuestionBank relationships
            modelBuilder.Entity<QuestionBank>()
                .HasOne(q => q.Lecturer)
                .WithMany(l => l.QuestionBanks)
                .HasForeignKey(q => q.LecturerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<QuestionBank>()
                .HasOne(q => q.Course)
                .WithMany(c => c.QuestionBanks)
                .HasForeignKey(q => q.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // AssessmentQuestion relationships
            modelBuilder.Entity<AssessmentQuestion>()
                .HasOne(aq => aq.Assessment)
                .WithMany(a => a.AssessmentQuestions)
                .HasForeignKey(aq => aq.AssessmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AssessmentQuestion>()
                .HasOne(aq => aq.QuestionBank)
                .WithMany(q => q.AssessmentQuestions)
                .HasForeignKey(aq => aq.QuestionBankId)
                .OnDelete(DeleteBehavior.Restrict);

            // AssessmentResult relationships
            modelBuilder.Entity<AssessmentResult>()
                .HasOne(ar => ar.Assessment)
                .WithMany(a => a.AssessmentResults)
                .HasForeignKey(ar => ar.AssessmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AssessmentResult>()
                .HasOne(ar => ar.Student)
                .WithMany(s => s.AssessmentResults)
                .HasForeignKey(ar => ar.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // XAF Security model configuration
            modelBuilder.Entity<ApplicationUser>(b =>
            {
                b.HasIndex(u => u.UserName).IsUnique();
                // Required: XAF's ReloadPermissions() calls EntityEntry.Reload() which
                // needs original values — only available with this strategy.
                b.HasChangeTrackingStrategy(
                    ChangeTrackingStrategy.ChangingAndChangedNotificationsWithOriginalValues);
            });

            modelBuilder.Entity<PermissionPolicyRole>(b =>
            {
                b.HasChangeTrackingStrategy(
                    ChangeTrackingStrategy.ChangingAndChangedNotificationsWithOriginalValues);
            });

            modelBuilder.Entity<ApplicationUserLoginInfo>(b =>
            {
                b.HasChangeTrackingStrategy(
                    ChangeTrackingStrategy.ChangingAndChangedNotificationsWithOriginalValues);
            });
        }
    }

    /// <summary>
    /// Design-time factory for EF Core migrations.
    /// </summary>
    public class StudentAssessmentDesignTimeDbContextFactory
        : IDesignTimeDbContextFactory<StudentAssessmentEFCoreDbContext>
    {
        public StudentAssessmentEFCoreDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<StudentAssessmentEFCoreDbContext>();
            optionsBuilder.UseSqlite("Data Source=ICTU_StudentAssessment.db");
            optionsBuilder.UseLazyLoadingProxies();
            return new StudentAssessmentEFCoreDbContext(optionsBuilder.Options);
        }
    }
}
