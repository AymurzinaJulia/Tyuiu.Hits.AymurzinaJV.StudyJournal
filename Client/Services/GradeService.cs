using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.EntityFrameworkCore;

namespace Client.Services {
    public class GradeService : IGradeService {
        private readonly IJSRuntime _jsRuntime;
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public GradeService(IJSRuntime jsRuntime, IDbContextFactory<AppDbContext> contextFactory) {
            _jsRuntime = jsRuntime;
            _contextFactory = contextFactory;
        }

        public async Task<List<Grade>> GetGradesAsync() {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Grades.ToListAsync();
        }

        public async Task<List<Grade>> GetGradesByStudentAsync(int studentId) {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Grades
                .Where(g => g.StudentId == studentId)
                .ToListAsync();
        }

        public async Task<List<Grade>> GetGradesByCourseAsync(int courseId) {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Grades
                .Where(g => g.CourseId == courseId)
                .ToListAsync();
        }

        public async Task<Grade> GetGradeAsync(int gradeId) {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Grades.FindAsync(gradeId);
        }

        public async Task AddGradeAsync(Grade grade) {
            using var context = await _contextFactory.CreateDbContextAsync();
            await context.Grades.AddAsync(grade);
            await context.SaveChangesAsync();
        }

        public async Task UpdateGradeAsync(Grade grade) {
            using var context = await _contextFactory.CreateDbContextAsync();
            context.Grades.Update(grade);
            await context.SaveChangesAsync();
        }

        public async Task DeleteGradeAsync(int gradeId) {
            using var context = await _contextFactory.CreateDbContextAsync();
            var gradeToDelete = await context.Grades.FindAsync(gradeId);
            if (gradeToDelete != null) {
                context.Grades.Remove(gradeToDelete);
                await context.SaveChangesAsync();
            }
        }
    }
}
