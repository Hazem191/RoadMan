using Microsoft.EntityFrameworkCore;

namespace RoadMan.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // تكوين المفاتيح المركبة
            modelBuilder.Entity<UserJob>().HasKey(uj => new { uj.UserID, uj.JobID });
            modelBuilder.Entity<ServiceTrack>().HasKey(st => new { st.ServiceID, st.TrackID });
            modelBuilder.Entity<UserTrack>().HasKey(ut => new { ut.UserID, ut.TrackID });
            modelBuilder.Entity<ServiceJob>().HasKey(sj => new { sj.ServiceID, sj.JobID });

            // تكوين العلاقات
            // 1. UserJob
            modelBuilder.Entity<UserJob>()
                .HasOne(uj => uj.User)
                .WithMany(u => u.UserJobs)
                .HasForeignKey(uj => uj.UserID);

            modelBuilder.Entity<UserJob>()
                .HasOne(uj => uj.Job)
                .WithMany(j => j.UserJobs)
                .HasForeignKey(uj => uj.JobID);

            // 2. ServiceTrack
            modelBuilder.Entity<ServiceTrack>()
                .HasOne(st => st.ExternalService)
                .WithMany(es => es.ServiceTracks)
                .HasForeignKey(st => st.ServiceID);

            modelBuilder.Entity<ServiceTrack>()
                .HasOne(st => st.Track)
                .WithMany(t => t.ServiceTracks)
                .HasForeignKey(st => st.TrackID);

            // 3. UserTrack
            modelBuilder.Entity<UserTrack>()
                .HasOne(ut => ut.User)
                .WithMany(u => u.UserTracks)
                .HasForeignKey(ut => ut.UserID);

            modelBuilder.Entity<UserTrack>()
                .HasOne(ut => ut.Track)
                .WithMany(t => t.UserTracks)
                .HasForeignKey(ut => ut.TrackID);

            // 4. ServiceJob
            modelBuilder.Entity<ServiceJob>()
                .HasOne(sj => sj.ExternalService)
                .WithMany(es => es.ServiceJobs)
                .HasForeignKey(sj => sj.ServiceID);

            modelBuilder.Entity<ServiceJob>()
                .HasOne(sj => sj.Job)
                .WithMany(j => j.ServiceJobs)
                .HasForeignKey(sj => sj.JobID);

            // 5. User ↔ Progress (واحد-لواحد)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Progress)
                .WithOne(p => p.User)
                .HasForeignKey<Progress>(p => p.UserID);

            modelBuilder.Entity<User>()
               .HasIndex(u => u.Email)
               .IsUnique();

            // 6. Admin ↔ Notifications (واحد-لكثير)
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Admin)
                .WithMany(a => a.Notifications)
                .HasForeignKey(n => n.AdminID);

            // 7. User ↔ Notifications (واحد-لكثير)
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserID);

            //8. User ↔ Recommendation (واحد-لواحد)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Recommendation)
                .WithOne(r => r.User)
                .HasForeignKey<Recommendation>(r => r.UserID);

            // الفهارس
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // القيم الافتراضية
            modelBuilder.Entity<Notification>()
                .Property(n => n.Timestamp)
                .HasDefaultValueSql("GETDATE()");

            // Define relationships using Fluent API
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
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<UserJob> UserJobs { get; set; }
        public DbSet<ServiceJob> ServiceJobs { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Progress> Progresses { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<UserTrack> UserTracks { get; set; }
        public DbSet<ExternalService> ExternalServices { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<ServiceTrack> ServiceTracks { get; set; }
        public DbSet<Questionnaire> Questionnaires { get; set; }
        public DbSet<QuestionnaireAnswer> QuestionnaireAnswers { get; set; }
        public DbSet<UserQuestionnaireAnswer> UserQuestionnaireAnswers { get; set; }
    }
}