using Microsoft.EntityFrameworkCore;
using StudentCoursesApp.Models;

namespace StudentCoursesApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Define relationships
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);

            // SQLite-friendly string columns
            modelBuilder.Entity<Student>()
                .Property(s => s.Name)
                .HasColumnType("TEXT")
                .HasMaxLength(200); // optional, SQLite ignores length

            modelBuilder.Entity<Course>()
                .Property(c => c.Title)
                .HasColumnType("TEXT")
                .HasMaxLength(200);

            modelBuilder.Entity<Enrollment>()
                .Property(e => e.Grade)
                .HasColumnType("TEXT")
                .HasMaxLength(10);
        }


    }
}
