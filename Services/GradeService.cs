using Microsoft.EntityFrameworkCore;
using Tyuiu.Hits.AymurzinaJV.StudyJournal.Data;
using Tyuiu.Hits.AymurzinaJV.StudyJournal.Models;

namespace Tyuiu.Hits.AymurzinaJV.StudyJournal.Services;

public sealed class GradeService(IDbContextFactory<JournalDbContext> contextFactory) : IGradeService
{
    public async Task<List<GradeRow>> GetAllAsync(GradeFilter filter)
    {
        await using var db = await contextFactory.CreateDbContextAsync();
        var query = db.Grades.AsNoTracking().AsQueryable();
        if (filter.StudentId is not null) query = query.Where(grade => grade.StudentId == filter.StudentId);
        if (filter.CourseId is not null) query = query.Where(grade => grade.CourseId == filter.CourseId);
        if (filter.GradeType is not null) query = query.Where(grade => grade.GradeType == filter.GradeType);
        if (filter.MinimumValue is not null) query = query.Where(grade => grade.Value >= filter.MinimumValue);
        var rows = await query.Join(db.Students, grade => grade.StudentId, student => student.Id, (grade, student) => new { grade, student })
            .Join(db.Courses, item => item.grade.CourseId, course => course.Id, (item, course) => new { item.grade, item.student, course })
            .Join(db.Teachers, item => item.course.TeacherId, teacher => teacher.Id, (item, teacher) => new GradeRow(item.grade, item.student, item.course, teacher))
            .ToListAsync();
        var search = filter.Search.Trim();
        return rows.Where(row => string.IsNullOrWhiteSpace(search) || row.Student.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) || row.Student.Group.Contains(search, StringComparison.OrdinalIgnoreCase) || row.Course.Title.Contains(search, StringComparison.OrdinalIgnoreCase)).OrderByDescending(row => row.Grade.Date).ThenBy(row => row.Student.FullName).ToList();
    }

    public async Task<List<Student>> GetStudentsAsync() { await using var db = await contextFactory.CreateDbContextAsync(); return await db.Students.AsNoTracking().OrderBy(student => student.FullName).ToListAsync(); }
    public async Task<List<Course>> GetCoursesAsync() { await using var db = await contextFactory.CreateDbContextAsync(); return await db.Courses.AsNoTracking().OrderBy(course => course.Title).ToListAsync(); }
    public async Task<Grade?> GetByIdAsync(int id) { await using var db = await contextFactory.CreateDbContextAsync(); return await db.Grades.AsNoTracking().FirstOrDefaultAsync(grade => grade.Id == id); }
    public async Task SaveAsync(Grade grade)
    {
        if (grade.Date > DateOnly.FromDateTime(DateTime.Today)) throw new InvalidOperationException("Дата оценки не может быть в будущем");
        if (grade.GradeType is null || !Enum.IsDefined(grade.GradeType.Value)) throw new InvalidOperationException("Выберите корректный тип работы");
        await using var db = await contextFactory.CreateDbContextAsync();
        if (!await db.Students.AnyAsync(student => student.Id == grade.StudentId)) throw new InvalidOperationException("Выбранный студент не найден");
        if (!await db.Courses.AnyAsync(course => course.Id == grade.CourseId)) throw new InvalidOperationException("Выбранный курс не найден");
        if (grade.Id == 0) db.Grades.Add(grade); else db.Grades.Update(grade);
        await db.SaveChangesAsync();
    }
    public async Task DeleteAsync(int id) { await using var db = await contextFactory.CreateDbContextAsync(); var grade = await db.Grades.FindAsync(id); if (grade is null) throw new InvalidOperationException("Оценка не найдена"); db.Grades.Remove(grade); await db.SaveChangesAsync(); }
    public async Task<Dictionary<(int StudentId, int CourseId), double>> GetStatementAsync() { await using var db = await contextFactory.CreateDbContextAsync(); var grades = await db.Grades.AsNoTracking().ToListAsync(); return grades.GroupBy(grade => (grade.StudentId, grade.CourseId)).ToDictionary(group => group.Key, group => Math.Round(group.Average(grade => grade.Value), 2)); }
}
