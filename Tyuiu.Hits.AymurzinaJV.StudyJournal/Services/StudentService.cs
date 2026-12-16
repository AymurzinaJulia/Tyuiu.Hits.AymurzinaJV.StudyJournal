using Microsoft.EntityFrameworkCore;
using Tyuiu.Hits.AymurzinaJV.StudyJournal.Data;
using Tyuiu.Hits.AymurzinaJV.StudyJournal.Models;

namespace Tyuiu.Hits.AymurzinaJV.StudyJournal.Services;

public sealed class StudentService(IDbContextFactory<JournalDbContext> contextFactory) : IStudentService
{
    public async Task<List<Student>> GetAllAsync() { await using var db = await contextFactory.CreateDbContextAsync(); return await db.Students.AsNoTracking().OrderBy(student => student.Group).ThenBy(student => student.FullName).ToListAsync(); }
    public async Task<List<StudyGroup>> GetGroupsAsync() { await using var db = await contextFactory.CreateDbContextAsync(); return await db.StudyGroups.AsNoTracking().OrderBy(group => group.Name).ToListAsync(); }
    public async Task SaveGroupAsync(StudyGroup group) { await using var db = await contextFactory.CreateDbContextAsync(); if (await db.StudyGroups.AnyAsync(item => item.Id != group.Id && item.Name == group.Name)) throw new InvalidOperationException("Такая группа уже существует."); if (group.Id == 0) db.StudyGroups.Add(group); else db.StudyGroups.Update(group); await db.SaveChangesAsync(); }
    public async Task DeleteGroupAsync(int id) { await using var db = await contextFactory.CreateDbContextAsync(); var group = await db.StudyGroups.FindAsync(id); if (group is null) throw new InvalidOperationException("Группа не найдена."); if (await db.Students.AnyAsync(student => student.Group == group.Name)) throw new InvalidOperationException("Нельзя удалить группу, в которой есть студенты."); db.StudyGroups.Remove(group); await db.SaveChangesAsync(); }
    public async Task<Student?> GetByIdAsync(int id) { await using var db = await contextFactory.CreateDbContextAsync(); return await db.Students.AsNoTracking().FirstOrDefaultAsync(student => student.Id == id); }
    public async Task SaveAsync(Student student) { await using var db = await contextFactory.CreateDbContextAsync(); if (student.Id == 0) db.Students.Add(student); else db.Students.Update(student); await db.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { await using var db = await contextFactory.CreateDbContextAsync(); var student = await db.Students.FindAsync(id); if (student is null) throw new InvalidOperationException("Студент не найден"); db.Students.Remove(student); await db.SaveChangesAsync(); }
}
