using Microsoft.EntityFrameworkCore;
using RoadMan.Models.JobsModel;
using RoadMan.Models.NotificationModel;
using RoadMan.Models.Questionnaires;
using RoadMan.Models.RecommendationModel;
using RoadMan.Models.RecommendationModel.Quizzes;
using RoadMan.Models.TracksModel;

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
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserID);
                entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Job>(entity =>
            {
                entity.HasKey(j => j.JobId);
                entity.Property(j => j.Title).IsRequired().HasMaxLength(100);
                entity.Property(j => j.Description).IsRequired().HasMaxLength(500);
                entity.HasIndex(j => j.Title);
                entity.HasMany(j => j.JobResources)
                      .WithOne(jr => jr.Job)
                      .HasForeignKey(jr => jr.JobId);
                entity.HasOne(j => j.Track)
                      .WithMany(t => t.Jobs)
                      .HasForeignKey(j => j.TrackId);
            });

            modelBuilder.Entity<JobResource>(entity =>
            {
                entity.HasKey(jr => jr.JobResourceId);
                entity.Property(jr => jr.Level).IsRequired().HasMaxLength(50);
                entity.HasIndex(jr => jr.Level);
            });

            modelBuilder.Entity<Track>(entity =>
            {
                entity.HasKey(t => t.TrackId);
                entity.Property(t => t.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(t => t.Name).IsUnique();
            });

            modelBuilder.Entity<TrackResource>(entity =>
            {
                entity.HasKey(tr => tr.TrackResourceId);
                entity.HasOne(tr => tr.Track)
                      .WithMany(t => t.TrackResources)
                      .HasForeignKey(tr => tr.TrackId);
                entity.HasIndex(tr => tr.Level);
            });

            modelBuilder.Entity<Questionnaire>(entity =>
            {
                entity.HasKey(q => q.Id);
                entity.HasMany(q => q.QuestionnaireAnswers)
                      .WithOne(qa => qa.Questionnaire)
                      .HasForeignKey(qa => qa.QuestionnaireId);
            });

            modelBuilder.Entity<UserRecommendation>(entity =>
            {
                entity.HasKey(ur => ur.Id);
                entity.HasOne(ur => ur.User)
                      .WithMany(u => u.UserRecommendations)
                      .HasForeignKey(ur => ur.UserId);
                entity.HasOne(ur => ur.Track)
                      .WithMany()
                      .HasForeignKey(ur => ur.TrackId);
                entity.HasIndex(ur => new { ur.UserId, ur.TrackId });
            });

            modelBuilder.Entity<UserRecommendationResource>(entity =>
            {
                entity.HasKey(urr => urr.Id);

                entity.HasOne(urr => urr.UserRecommendation)
                      .WithMany(ur => ur.UserRecommendationResources)
                      .HasForeignKey(urr => urr.UserRecommendationId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(urr => urr.TrackResource)
                      .WithMany()
                      .HasForeignKey(urr => urr.ResourceId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<UserQuestionnaireAnswer>(entity =>
            {
                entity.HasKey(uqa => uqa.Id);
                entity.HasIndex(uqa => uqa.QuestionnaireId);
                entity.HasIndex(uqa => uqa.UserId);
            });
            ;
            modelBuilder.Entity<NotificationMessage>(entity =>
            {
                entity.HasKey(n => n.Id);

                entity.Property(n => n.Message).IsRequired();

                entity.HasOne(n => n.Track)
                      .WithMany()
                      .HasForeignKey(n => n.TrackId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<UserNotification>(entity =>
            {
                entity.HasKey(un => un.Id);

                entity.Property(un => un.Text).IsRequired();

                entity.Property(un => un.CreationDate).HasDefaultValueSql("GETDATE()");

                entity.HasOne(un => un.NotificationMessage)
                      .WithMany()
                      .HasForeignKey(un => un.NotificationMessageId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(un => un.User)
                      .WithMany(u => u.UserNotifications)
                      .HasForeignKey(un => un.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Quiz>(entity =>
            {
                entity
                    .HasIndex(c => new { c.UserRecommendationId, c.UserRecommendationResourceId })
                    .IsUnique();

                entity
                 .HasOne(c => c.UserRecommendationResource)
                 .WithMany(x => x.Quizzes)
                 .HasForeignKey(c => c.UserRecommendationResourceId)
                 .OnDelete(DeleteBehavior.NoAction);
            });
        }

        // ✅ DbSets
        public DbSet<Admin> Admins { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobResource> JobResources { get; set; }
        public DbSet<FavoriteJob> FavoriteJobs { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<TrackResource> TrackResources { get; set; }
        public DbSet<Questionnaire> Questionnaires { get; set; }
        public DbSet<QuestionnaireAnswer> QuestionnaireAnswers { get; set; }
        public DbSet<UserQuestionnaireAnswer> UserQuestionnaireAnswers { get; set; }
        public DbSet<UserRecommendation> UserRecommendations { get; set; }
        public DbSet<UserRecommendationResource> UserRecommendationResources { get; set; }
        public DbSet<NotificationMessage> NotificationMessages { get; set; }
        public DbSet<UserNotification> UserNotifications { get; set; }

        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<QuizQuestion> QuizQuestions { get; set; }
        public DbSet<QuizQuestionAnswer> QuizQuestionAnswers { get; set; }
        public DbSet<UserRecommendationJob> UserRecommendationJobs { get; set; }
        public DbSet<TrackResourceLesson> TrackResourceLessons { get; set; }
        public DbSet<UserLessonProgress> UserLessonProgress { get; set; }
    }
}