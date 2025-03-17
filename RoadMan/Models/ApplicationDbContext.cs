using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RoadMan.Models.Ai;
using RoadMan.Models.Questionnaires;
using RoadMan.Models.User_Assignments.Assignments;
using RoadMan.Models.User_Assignments.Quizzes;
using RoadMan.Models.Users;

namespace RoadMan.Models
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IConfiguration configuration) : base(options)
        {
            _configuration = configuration;

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            base.OnModelCreating(modelBuilder);
            var youtubeApiKey = _configuration["AppSettings:YouTubeAPI"];
            modelBuilder.Entity<AppSetting>().HasData(
           new AppSetting { Id = 1, Key = "YouTubeAPI", Value = youtubeApiKey }
             );
            // ✅ تكوين المفاتيح المركبة
            modelBuilder.Entity<UserJob>().HasKey(uj => new { uj.UserID, uj.JobID });
            modelBuilder.Entity<UserTrack>().HasKey(ut => new { ut.UserID, ut.TrackID });

            // ✅ العلاقات بين الكيانات المختلفة

            // 1. UserJob
            modelBuilder.Entity<UserJob>()
                .HasOne(uj => uj.User)
                .WithMany(u => u.UserJobs)
                .HasForeignKey(uj => uj.UserID);

            modelBuilder.Entity<UserJob>()
                .HasOne(uj => uj.Job)
                .WithMany(j => j.UserJobs)
                .HasForeignKey(uj => uj.JobID);


            // 3. UserTrack
            modelBuilder.Entity<UserTrack>()
                .HasOne(ut => ut.User)
                .WithMany(u => u.UserTracks)
                .HasForeignKey(ut => ut.UserID)
                .OnDelete(DeleteBehavior.Cascade); // إضافة الحذف التلقائي

            // 5. User ↔ Progress (واحد-لواحد)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Progress)
                .WithOne(p => p.User)
                .HasForeignKey<Progress>(p => p.UserID);

            // 6. User ↔ Recommendation (واحد-لواحد)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Recommendation)
                .WithOne(r => r.User)
                .HasForeignKey<Recommendation>(r => r.UserID)
                .OnDelete(DeleteBehavior.Cascade); // عند حذف المستخدم، تحذف التوصية

            // 7. Recommendation ↔ Track (واحد-لواحد اختياري)
            modelBuilder.Entity<Recommendation>()
                .HasOne(r => r.Track)
                .WithMany()
                .HasForeignKey(r => r.TrackId)
                .OnDelete(DeleteBehavior.SetNull); // عند حذف التراك، تبقى التوصية لكن TrackId يصبح null

            // 8. Recommendation ↔ Job (واحد-لواحد اختياري)
            modelBuilder.Entity<Recommendation>()
                .HasOne(r => r.Job)
                .WithMany()
                .HasForeignKey(r => r.JobId)
                .OnDelete(DeleteBehavior.SetNull); // عند حذف الوظيفة، تبقى التوصية لكن JobId يصبح null

            // ✅ الفهارس
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // ✅ القيم الافتراضية
            modelBuilder.Entity<Notification>()
                .Property(n => n.Timestamp)
                .HasDefaultValueSql("GETDATE()");

            // ✅ العلاقات بين Questionnaire والـ Answers
            modelBuilder.Entity<Questionnaire>()
                .HasMany(q => q.QuestionnaireAnswers)
                .WithOne(qa => qa.Questionnaire)
                .HasForeignKey(qa => qa.QuestionnaireId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete for Questionnaire -> QuestionnaireAnswers

            modelBuilder.Entity<UserQuestionnaireAnswer>()
                .HasOne(uqa => uqa.Questionnaire)
                .WithMany()
                .HasForeignKey(uqa => uqa.QuestionnaireId)
                .OnDelete(DeleteBehavior.NoAction); // Disable cascade delete for UserQuestionnaireAnswer -> Questionnaire

            modelBuilder.Entity<UserQuestionnaireAnswer>()
                .HasOne(uqa => uqa.QuestionnaireAnswer)
                .WithMany()
                .HasForeignKey(uqa => uqa.QuestionnaireAnswerId)
                .OnDelete(DeleteBehavior.NoAction); // Disable cascade delete for UserQuestionnaireAnswer -> QuestionnaireAnswer

            modelBuilder.Entity<UserQuestionnaireAnswer>()
                .HasOne(uqa => uqa.User)
                .WithMany()
                .HasForeignKey(uqa => uqa.UserId)
                .OnDelete(DeleteBehavior.NoAction); // Disable cascade delete for UserQuestionnaireAnswer -> User

            modelBuilder.Entity<UserAssignment>()
                .HasOne(ua => ua.User)
                .WithMany(u => u.UserAssignments)
                .HasForeignKey(ua => ua.UserID);

            modelBuilder.Entity<UserAssignment>()
                .HasOne(ua => ua.Assignment)
                .WithMany(a => a.UserAssignments)
                .HasForeignKey(ua => ua.AssignmentID);

            modelBuilder.Entity<AssignmentProgress>()
                .HasOne(ap => ap.User)
                .WithMany()
                .HasForeignKey(ap => ap.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AssignmentProgress>()
                .HasOne(ap => ap.Assignment)
                .WithMany()
                .HasForeignKey(ap => ap.AssignmentID)
                .OnDelete(DeleteBehavior.Cascade);

        }

        // ✅ DbSets
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<UserJob> UserJobs { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Progress> Progresses { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<UserTrack> UserTracks { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<Questionnaire> Questionnaires { get; set; }
        public DbSet<QuestionnaireAnswer> QuestionnaireAnswers { get; set; }
        public DbSet<UserQuestionnaireAnswer> UserQuestionnaireAnswers { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<UserAssignment> UserAssignments { get; set; }
        public DbSet<AssignmentProgress> AssignmentProgresses { get; set; }
        public DbSet<Question> Question { get; set; }
        public DbSet<Quiz> Quiz { get; set; }
        public DbSet<QuizProgress> QuizProgress { get; set; }

        public DbSet<AppSetting> AppSettings { get; set; }


    }
}
