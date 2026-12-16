using Tyuiu.Hits.AymurzinaJV.StudyJournal.Models;

namespace Tyuiu.Hits.AymurzinaJV.StudyJournal.Services;

public interface ICourseService
{
    Task<List<Course>> GetAllAsync();
    Task<List<Teacher>> GetTeachersAsync();
    Task SaveTeacherAsync(Teacher teacher);
    Task DeleteTeacherAsync(int id);
    Task SaveAsync(Course course);
    Task DeleteAsync(int id);
}
