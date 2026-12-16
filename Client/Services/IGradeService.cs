using System.Collections.Generic;
using System.Threading.Tasks;

namespace Client.Services {
    public interface IGradeService {
        Task<List<Grade>> GetGradesAsync();
        Task<List<Grade>> GetGradesByStudentAsync(int studentId);
        Task<List<Grade>> GetGradesByCourseAsync(int courseId);
        Task<Grade> GetGradeAsync(int gradeId);
        Task AddGradeAsync(Grade grade);
        Task UpdateGradeAsync(Grade grade);
        Task DeleteGradeAsync(int gradeId);
    }
}
