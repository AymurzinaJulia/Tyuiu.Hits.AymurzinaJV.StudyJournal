using Tyuiu.Hits.AymurzinaJV.StudyJournal.Models;

namespace Tyuiu.Hits.AymurzinaJV.StudyJournal.Services;

public interface IGradeService
{
    Task<List<GradeRow>> GetAllAsync(GradeFilter filter);
    Task<List<Student>> GetStudentsAsync();
    Task<List<Course>> GetCoursesAsync();
    Task<Grade?> GetByIdAsync(int id);
    Task SaveAsync(Grade grade);
    Task SaveBatchAsync(IReadOnlyCollection<Grade> grades);
    Task DeleteAsync(int id);
    Task<Dictionary<(int StudentId, int CourseId), double>> GetStatementAsync();
}
