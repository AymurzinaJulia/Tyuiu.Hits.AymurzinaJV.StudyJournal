using Microsoft.EntityFrameworkCore;
using Tyuiu.Hits.AymurzinaJV.StudyJournal.Models;

namespace Tyuiu.Hits.AymurzinaJV.StudyJournal.Data;

public static class JournalSeed
{
    private static readonly string[] StudentNames =
    [
        "Анна Смирнова", "Максим Иванов", "Елена Петрова", "Дмитрий Соколов", "София Морозова",
        "Артём Козлов", "Виктория Новикова", "Илья Попов", "Полина Фёдорова", "Никита Васильев",
        "Алина Белова", "Роман Павлов", "Мария Волкова", "Иван Крылов", "Дарья Орлова",
        "Кирилл Михайлов", "Анастасия Лебедева", "Матвей Фомин", "Ольга Гусева", "Степан Тихонов"
    ];

    public static async Task InitializeAsync(JournalDbContext db)
    {
        await db.Database.EnsureCreatedAsync();
        await EnsureGroupSchemaAsync(db);
        await EnsureGradeSchemaAsync(db);
        await NormalizeExistingGradesAsync(db);
        await SyncGroupsAsync(db);

        if (await db.Students.AnyAsync())
        {
            await EnsureAdditionalStudentsAsync(db);
            return;
        }

        db.Teachers.AddRange(
            new Teacher { Id = 1, FullName = "Кузнецов Алексей Викторович", Initials = "КВ", Email = "kuznetsov@studyjournal.ru", Department = "Информационные технологии" },
            new Teacher { Id = 2, FullName = "Волкова Ирина Николаевна", Initials = "ВН", Email = "volkova@studyjournal.ru", Department = "Информационные технологии" },
            new Teacher { Id = 3, FullName = "Лебедева Ольга Петровна", Initials = "ЛО", Email = "lebedeva@studyjournal.ru", Department = "Математика" },
            new Teacher { Id = 4, FullName = "Орлов Роман Сергеевич", Initials = "ОР", Email = "orlov@studyjournal.ru", Department = "Дизайн" });
        db.Students.AddRange(StudentNames.Select((name, index) => CreateStudent(index + 1, name)));
        db.Courses.AddRange(new Course { Id = 1, Title = "Программирование", TeacherId = 1 }, new Course { Id = 2, Title = "Базы данных", TeacherId = 2 }, new Course { Id = 3, Title = "Математический анализ", TeacherId = 3 }, new Course { Id = 4, Title = "Проектирование интерфейсов", TeacherId = 4 });

        var random = new Random(42);
        var grades = new List<Grade>();
        var id = 1;
        foreach (var studentId in Enumerable.Range(1, StudentNames.Length))
        foreach (var courseId in Enumerable.Range(1, 4))
        foreach (var type in new[] { GradeType.Homework, GradeType.Test, GradeType.Exam })
        {
            grades.Add(new Grade { Id = id++, StudentId = studentId, CourseId = courseId, Value = random.Next(2, 16), GradeType = type, Date = DateOnly.FromDateTime(DateTime.Today.AddDays(-random.Next(1, 100))), Comment = "Работа проверена" });
        }
        db.Grades.AddRange(grades);
        await db.SaveChangesAsync();
        await SyncGroupsAsync(db);
    }

    private static Student CreateStudent(int id, string name) => new() { Id = id, FullName = name, Group = id % 3 == 0 ? "ПИ-22" : id % 2 == 0 ? "ИТ-21" : "ДИ-23", Email = $"student{id}@studyjournal.ru" };

    private static async Task NormalizeExistingGradesAsync(JournalDbContext db) => await db.Database.ExecuteSqlRawAsync("UPDATE Grades SET Value = (abs(Id) % 14) + 2, GradeType = ((abs(Id) - 1) % 5) + 1, Comment = 'Работа проверена'");

    private static async Task EnsureAdditionalStudentsAsync(JournalDbContext db)
    {
        var existingNames = await db.Students.Select(student => student.FullName).ToListAsync();
        var newNames = StudentNames.Where(name => !existingNames.Contains(name)).ToList();
        if (newNames.Count == 0) return;
        var nextId = (await db.Students.Select(student => (int?)student.Id).MaxAsync() ?? 0) + 1;
        db.Students.AddRange(newNames.Select((name, index) => CreateStudent(nextId + index, name)));
        await db.SaveChangesAsync();
    }

    private static async Task EnsureGroupSchemaAsync(JournalDbContext db) => await db.Database.ExecuteSqlRawAsync("CREATE TABLE IF NOT EXISTS StudyGroups (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL)");

    private static async Task SyncGroupsAsync(JournalDbContext db)
    {
        var groups = await db.Students.Select(student => student.Group).Distinct().ToListAsync();
        foreach (var group in groups.Where(group => !string.IsNullOrWhiteSpace(group)))
        {
            if (!await db.StudyGroups.AnyAsync(item => item.Name == group)) db.StudyGroups.Add(new StudyGroup { Name = group });
        }
        await db.SaveChangesAsync();
    }

    private static async Task EnsureGradeSchemaAsync(JournalDbContext db)
    {
        var connection = db.Database.GetDbConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA table_info('Grades')";
        var hasMaxValue = false;
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                if (string.Equals(reader.GetString(1), "MaxValue", StringComparison.OrdinalIgnoreCase)) { hasMaxValue = true; break; }
            }
        }
        if (!hasMaxValue)
        {
            command.CommandText = "ALTER TABLE Grades ADD COLUMN MaxValue INTEGER NOT NULL DEFAULT 100";
            await command.ExecuteNonQueryAsync();
        }
    }
}
