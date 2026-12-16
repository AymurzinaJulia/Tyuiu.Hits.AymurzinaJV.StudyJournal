using System.ComponentModel.DataAnnotations;

namespace Tyuiu.Hits.AymurzinaJV.StudyJournal.Models;

public enum GradeType
{
    [Display(Name = "Домашняя работа")]
    Homework = 1,
    [Display(Name = "Контрольная работа")]
    Test = 2,
    [Display(Name = "Экзамен")]
    Exam = 3,
    [Display(Name = "Зачёт")]
    Credit = 4,
    [Display(Name = "Другое")]
    Other = 5
}

public sealed class StudyGroup
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите название группы")]
    [StringLength(40, ErrorMessage = "Название группы не должно быть длиннее 40 символов")]
    public string Name { get; set; } = string.Empty;
}

public sealed class GradeWorkParameters
{
    [Range(1, int.MaxValue, ErrorMessage = "Выберите курс")]
    public int CourseId { get; set; }
    [Required(ErrorMessage = "Выберите тип работы")]
    public GradeType? GradeType { get; set; }
    [NotFutureDate]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [StringLength(500, ErrorMessage = "Комментарий не должен быть длиннее 500 символов")]
    public string Comment { get; set; } = string.Empty;
}

public sealed class NotFutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is DateOnly date && date <= DateOnly.FromDateTime(DateTime.Today);
    public override string FormatErrorMessage(string name) => "Дата не может быть в будущем";
}

public sealed class Student
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите ФИО студента")]
    [StringLength(120, ErrorMessage = "ФИО не должно быть длиннее 120 символов")]
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "Укажите группу")]
    public string Group { get; set; } = string.Empty;
    [EmailAddress(ErrorMessage = "Введите корректный email")]
    public string Email { get; set; } = string.Empty;
}

public sealed class Teacher
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите ФИО преподавателя")]
    [StringLength(120, ErrorMessage = "ФИО не должно быть длиннее 120 символов")]
    public string FullName { get; set; } = string.Empty;
    [EmailAddress(ErrorMessage = "Введите корректный email")]
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
}

public sealed class Course
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите название курса")]
    [StringLength(120, ErrorMessage = "Название курса не должно быть длиннее 120 символов")]
    public string Title { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "Выберите преподавателя")]
    public int TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
}

public sealed class Grade
{
    public int Id { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Выберите студента")]
    public int StudentId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Выберите курс")]
    public int CourseId { get; set; }
    [Range(0, 100, ErrorMessage = "Оценка должна быть от 0 до 100")]
    public int Value { get; set; }
    [Required(ErrorMessage = "Выберите тип работы")]
    public GradeType? GradeType { get; set; }
    [NotFutureDate]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [StringLength(500, ErrorMessage = "Комментарий не должен быть длиннее 500 символов")]
    public string Comment { get; set; } = string.Empty;
}

public sealed record GradeRow(Grade Grade, Student Student, Course Course, Teacher Teacher);

public sealed class GradeFilter
{
    public string Search { get; set; } = string.Empty;
    public int? StudentId { get; set; }
    public int? CourseId { get; set; }
    public string? Group { get; set; }
    public int? TeacherId { get; set; }
    public GradeType? GradeType { get; set; }
    public int? MinimumValue { get; set; }
}

public sealed record JournalSnapshot(IReadOnlyList<Student> Students, IReadOnlyList<Course> Courses, IReadOnlyList<Teacher> Teachers, IReadOnlyList<GradeRow> Rows);
