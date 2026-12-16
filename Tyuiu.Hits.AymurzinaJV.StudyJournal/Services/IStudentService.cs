using Tyuiu.Hits.AymurzinaJV.StudyJournal.Models;

namespace Tyuiu.Hits.AymurzinaJV.StudyJournal.Services;

public interface IStudentService
{
    Task<List<Student>> GetAllAsync();
    Task<List<StudyGroup>> GetGroupsAsync();
    Task SaveGroupAsync(StudyGroup group);
    Task DeleteGroupAsync(int id);
    Task<Student?> GetByIdAsync(int id);
    Task SaveAsync(Student student);
    Task DeleteAsync(int id);
}
