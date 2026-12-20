
using LearnerProgress.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace LearnerProgress.Data
{
    public class LearnerDbContext : DbContext
    {
        public LearnerDbContext(DbContextOptions<LearnerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Learner> Learners { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Learner>(entity =>
            {
                entity.HasKey(l => l.LearnerId);

                entity.Property(l => l.LearnerName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(l => l.Email)
                    .IsRequired()
                    .HasMaxLength(150)
                    .IsUnicode(false);

                entity.HasIndex(l => l.Email).IsUnique();
            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.CourseId);

                entity.Property(c => c.CourseName)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(c => c.DurationInHours)
                    .IsRequired();
            });

            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.EnrollmentId);

                entity.Property(e => e.EnrollmentDate)
                    .IsRequired();

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.HasOne(e => e.Learner)
                    .WithMany(l => l.Enrollments)
                    .HasForeignKey(e => e.LearnerId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                    .WithMany(c => c.Enrollments)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
