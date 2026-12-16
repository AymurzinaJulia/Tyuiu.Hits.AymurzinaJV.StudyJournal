using Microsoft.EntityFrameworkCore;
using Tyuiu.Hits.AymurzinaJV.StudyJournal.Data;
using Tyuiu.Hits.AymurzinaJV.StudyJournal.Models;

namespace Tyuiu.Hits.AymurzinaJV.StudyJournal.Services;

public sealed class CourseService(IDbContextFactory<JournalDbContext> contextFactory) : ICourseService
{
    public async Task<List<Course>> GetAllAsync() { await using var db = await contextFactory.CreateDbContextAsync(); return await db.Courses.Include(course => course.Teacher).AsNoTracking().OrderBy(course => course.Title).ToListAsync(); }
    public async Task<List<Teacher>> GetTeachersAsync() { await using var db = await contextFactory.CreateDbContextAsync(); return await db.Teachers.AsNoTracking().OrderBy(teacher => teacher.FullName).ToListAsync(); }
    public async Task SaveTeacherAsync(Teacher teacher) { await using var db = await contextFactory.CreateDbContextAsync(); if (teacher.Id == 0) db.Teachers.Add(teacher); else db.Teachers.Update(teacher); await db.SaveChangesAsync(); }
    public async Task DeleteTeacherAsync(int id) { await using var db = await contextFactory.CreateDbContextAsync(); var teacher = await db.Teachers.FindAsync(id); if (teacher is null) throw new InvalidOperationException("Преподаватель не найден."); if (await db.Courses.AnyAsync(course => course.TeacherId == id)) throw new InvalidOperationException("Нельзя удалить преподавателя, который назначен на курс."); db.Teachers.Remove(teacher); await db.SaveChangesAsync(); }
    public async Task SaveAsync(Course course) { if (string.IsNullOrWhiteSpace(course.Title)) throw new InvalidOperationException("Введите название курса."); if (course.TeacherId <= 0) throw new InvalidOperationException("Выберите преподавателя."); await using var db = await contextFactory.CreateDbContextAsync(); if (!await db.Teachers.AnyAsync(teacher => teacher.Id == course.TeacherId)) throw new InvalidOperationException("Выбранный преподаватель не найден."); if (course.Id == 0) db.Courses.Add(course); else db.Courses.Update(course); db.Entry(course).Property("Credits").CurrentValue = 0; await db.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { await using var db = await contextFactory.CreateDbContextAsync(); var course = await db.Courses.FindAsync(id); if (course is null) throw new InvalidOperationException("Курс не найден"); db.Courses.Remove(course); await db.SaveChangesAsync(); }
}
