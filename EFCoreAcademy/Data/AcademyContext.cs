using Microsoft.EntityFrameworkCore;
using EFCoreAcademy.Models;

namespace EFCoreAcademy.Data;

public class AcademyContext : DbContext
{
    public AcademyContext(DbContextOptions<AcademyContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Subject> Subjects => Set<Subject>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // --- One-to-One: Student <-> StudentProfile ---
        modelBuilder.Entity<Student>()
            .HasOne(s => s.Profile)
            .WithOne(p => p.Student)
            .HasForeignKey<StudentProfile>(p => p.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        // --- One-to-Many: Course -> Students ---
        modelBuilder.Entity<Student>()
            .HasOne(s => s.Course)
            .WithMany(c => c.Students)
            .HasForeignKey(s => s.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        // --- Many-to-Many: Student <-> Subject (таблица связи StudentSubject) ---
        modelBuilder.Entity<Student>()
            .HasMany(s => s.Subjects)
            .WithMany(sub => sub.Students)
            .UsingEntity(j => j.ToTable("StudentSubject"));
    }
}
