using Microsoft.EntityFrameworkCore;
using Tyuiu.Hits.AymurzinaJV.StudyJournal.Models;

namespace Tyuiu.Hits.AymurzinaJV.StudyJournal.Data;

public sealed class JournalDbContext(DbContextOptions<JournalDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<StudyGroup> StudyGroups => Set<StudyGroup>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Grade> Grades => Set<Grade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StudyGroup>().ToTable("StudyGroups");
        modelBuilder.Entity<Course>().Property<int>("Credits").HasDefaultValue(0).ValueGeneratedNever();
        modelBuilder.Entity<Course>().HasOne(course => course.Teacher).WithMany().HasForeignKey(course => course.TeacherId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Grade>().HasIndex(grade => new { grade.StudentId, grade.CourseId, grade.Date });
        modelBuilder.Entity<Grade>().HasIndex(grade => grade.GradeType);
        modelBuilder.Entity<Grade>().HasOne<Student>().WithMany().HasForeignKey(grade => grade.StudentId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Grade>().HasOne<Course>().WithMany().HasForeignKey(grade => grade.CourseId).OnDelete(DeleteBehavior.Cascade);
    }
}
