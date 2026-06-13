using Microsoft.EntityFrameworkCore;
using StudentEventManagement.Models;

namespace StudentEventManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Registration: Composite Primary Key (Many-to-Many) ---
            modelBuilder.Entity<Registration>()
                .HasKey(r => new { r.StudentId, r.EventId });

            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Student)
                .WithMany(s => s.Registrations)
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Event)
                .WithMany(e => e.Registrations)
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- Feedback ---
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.Event)
                .WithMany(e => e.Feedbacks)
                .HasForeignKey(f => f.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            // Rating validation is handled in FeedbackCreateDto (Range attribute)

            // --- Event ---
            modelBuilder.Entity<Event>()
                .Property(e => e.Name).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<Event>()
                .Property(e => e.Venue).IsRequired().HasMaxLength(300);

            // --- Student ---
            modelBuilder.Entity<Student>()
                .Property(s => s.Name).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<Student>()
                .Property(s => s.Email).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email).IsUnique();
        }
    }
}
