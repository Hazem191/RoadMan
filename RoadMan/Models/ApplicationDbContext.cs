using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RoadMan.Models.JobsModel;
using RoadMan.Models.Notification;
using RoadMan.Models.Questionnaires;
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
          
           

            //One-to-Many  Track و TrackResource
            modelBuilder.Entity<Track>()
              .HasMany(t => t.TrackResources)
              .WithOne(tr => tr.Track)
              .HasForeignKey(tr => tr.TrackId)
              .OnDelete(DeleteBehavior.Cascade);

            //  Many-to-One  Job و Track
            modelBuilder.Entity<Job>()
                .HasOne(j => j.Track)
                .WithMany(t => t.Jobs)
                .HasForeignKey(j => j.TrackId)
                .OnDelete(DeleteBehavior.Restrict); // لحماية المسارات من الحذف العشوائي

            // One-to-Many  Job و JobResource
            modelBuilder.Entity<Job>()
                .HasMany(j => j.JobResources)
                .WithOne(jr => jr.Job)
                .HasForeignKey(jr => jr.JobId)
                .OnDelete(DeleteBehavior.Cascade);


            // تعريف العلاقة بين User و MotivationMessage
            modelBuilder.Entity<MotivationMessage>()
                .HasOne(m => m.User) // رسائل تحفيزية مرتبطة بمستخدم واحد
                .WithMany(u => u.MotivationMessages) // يمكن أن يحتوي المستخدم على العديد من الرسائل التحفيزية
                .HasForeignKey(m => m.UserId); // المفتاح الخارجي الذي يربط الرسالة بالمستخدم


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

            // ✅ القيم الافتراضية
            modelBuilder.Entity<MotivationMessage>()
                .Property(n => n.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            // ✅ الفهارس
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }

        // ✅ DbSets
        public DbSet<Admin> Admins { get; set; }
        public DbSet<MotivationMessage> MotivationMessages { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Questionnaire> Questionnaires { get; set; }
        public DbSet<QuestionnaireAnswer> QuestionnaireAnswers { get; set; }
        public DbSet<UserQuestionnaireAnswer> UserQuestionnaireAnswers { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<TrackResource> TrackResources { get; set; }

        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobResource> JobResources { get; set; }


    }
}
