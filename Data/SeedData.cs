using Microsoft.EntityFrameworkCore;

namespace Data {
    public static class SeedData {
        public static void EnsureSeedData(AppDbContext context) {
            if (context.Students.Any()) return;

            context.Students.AddRange(
                new Student { Id = 1, Name = "Иван Иванов", Email = "ivan@ivanov.ru" },
                new Student { Id = 2, Name = "Мария Петрова", Email = "maria@petrova.ru" }
            );

            if (context.Courses.Any()) return;

            context.Courses.AddRange(
                new Course { Id = 1, Name = "Математика", Code = "MAT101" },
                new Course { Id = 2, Name = "Физика", Code = "PHY101" }
            );

            if (context.Grades.Any()) return;

            context.Grades.AddRange(
                new Grade { Id = 1, StudentId = 1, CourseId = 1, Score = 95.5, Date = DateTime.Now.AddDays(-30) },
                new Grade { Id = 2, StudentId = 1, CourseId = 2, Score = 88.0, Date = DateTime.Now.AddDays(-60) },
                new Grade { Id = 3, StudentId = 2, CourseId = 1, Score = 92.0, Date = DateTime.Now.AddDays(-90) }
            );

            context.SaveChanges();
        }
    }
}
