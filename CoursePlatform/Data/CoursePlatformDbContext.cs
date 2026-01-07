using Microsoft.EntityFrameworkCore;
using CoursePlatform.Models;

namespace CoursePlatform.Data;

public class CoursePlatformDbContext(DbContextOptions<CoursePlatformDbContext> options) : DbContext(options)
    {
        public DbSet<Person> People => Set<Person>();
        
        public DbSet<Course> Courses => Set<Course>();
        
        public DbSet<Lesson> Lessons => Set<Lesson>();
        
        public DbSet<Enrollment> Enrollments { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Enrollment>()
                .HasKey(p => new { p.StudentId, p.CourseId });
            
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Author)
                .WithMany(p => p.CreatedCourses)
                .HasForeignKey(c => c.AuthorId).
                OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(p => p.Enrollments)
                .HasForeignKey(e => e.StudentId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);
            
            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.Course)
                .WithMany(c => c.Lessons)
                .HasForeignKey(l => l.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
            
            
        }
    }
