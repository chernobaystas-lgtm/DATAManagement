using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using static System.Console;

namespace CodeFirst_EF2;

class Program
{
    static void Main(string[] args)
    {
        OutputEncoding = System.Text.Encoding.UTF8;
        InputEncoding = System.Text.Encoding.UTF8;

        using SampleContext db = new();

        while (true)
        {
            WriteLine("\n1. Пошук за кафедрою");
            WriteLine("2. Пошук курсу за назвою");
            WriteLine("3. Пошук студента за прізвищем");
            WriteLine("4. Пошук викладача за прізвищем");
            WriteLine("5. Пошук кафедри за адресою");
            WriteLine("6. CRUD (Додати / Змінити / Видалити)");
            WriteLine("0. Вихід");
            Write("Вибір: ");

            if (!int.TryParse(ReadLine(), out int choice)) continue;

            switch (choice)
            {
                case 1: SearchByDepartment(db); break;
                case 2: SearchByCourse(db); break;
                case 3: SearchStudent(db); break;
                case 4: SearchTeacher(db); break;
                case 5: SearchByAddress(db); break;
                case 6: CrudMenu(db); break;
                case 0: return;
            }
        }
    }


    static void SearchByDepartment(SampleContext db)
    {
        Write("Назва кафедри: ");
        string name = ReadLine() ?? "";

        var depts = db.Department
            .Include(d => d.Teachers)
                .ThenInclude(t => t.Courses)
                    .ThenInclude(c => c.Students)
            .Where(d => d.DepartmentName!.Contains(name))
            .ToList();

        foreach (var d in depts)
        {
            WriteLine($"\nКафедра: {d.DepartmentName}");
            WriteLine("Викладачі: " + string.Join(", ", d.Teachers.Select(t => $"{t.TeacherName} {t.TeacherLastName}")));
            var courses = d.Teachers.SelectMany(t => t.Courses).ToList();
            WriteLine("Курси: " + string.Join(", ", courses.Select(c => c.CourseName)));
            var students = courses.SelectMany(c => c.Students).Distinct().ToList();
            WriteLine("Студенти: " + string.Join(", ", students.Select(s => $"{s.Name} {s.LastName}")));
        }
    }

    static void SearchByCourse(SampleContext db)
    {
        Write("Назва курсу: ");
        string name = ReadLine() ?? "";

        var courses = db.Course
            .Include(c => c.Teacher)
            .Include(c => c.Students)
            .Where(c => c.CourseName!.Contains(name))
            .ToList();

        foreach (var c in courses)
        {
            WriteLine($"\nКурс: {c.CourseName} | Викладач: {c.Teacher?.TeacherName} {c.Teacher?.TeacherLastName}");
            WriteLine("Студенти: " + string.Join(", ", c.Students.Select(s => $"{s.Name} {s.LastName}")));
        }
    }

    static void SearchStudent(SampleContext db)
    {
        Write("Прізвище студента: ");
        string lastName = ReadLine() ?? "";

        var students = db.Student
            .Include(s => s.Courses)
                .ThenInclude(c => c.Teacher)
            .Where(s => s.LastName!.Contains(lastName))
            .ToList();

        foreach (var s in students)
        {
            WriteLine($"\nСтудент: {s.Name} {s.LastName}");
            foreach (var c in s.Courses)
                WriteLine($"  - {c.CourseName} (Викладач: {c.Teacher?.TeacherName} {c.Teacher?.TeacherLastName})");
        }
    }

    static void SearchTeacher(SampleContext db)
    {
        Write("Прізвище викладача: ");
        string lastName = ReadLine() ?? "";

        var teachers = db.Teacher
            .Include(t => t.Courses)
            .Where(t => t.TeacherLastName!.Contains(lastName))
            .ToList();

        foreach (var t in teachers)
        {
            WriteLine($"\nВикладач: {t.TeacherName} {t.TeacherLastName}");
            WriteLine("Курси: " + string.Join(", ", t.Courses.Select(c => c.CourseName)));
        }
    }

    static void SearchByAddress(SampleContext db)
    {
        Write("Місто або вулиця: ");
        string text = ReadLine() ?? "";

        var depts = db.Department
            .Include(d => d.Adress)
            .Where(d => d.Adress != null && (d.Adress.AdressCity!.Contains(text) || d.Adress.AdressStreet!.Contains(text)))
            .ToList();

        foreach (var d in depts)
            WriteLine($"Кафедра: {d.DepartmentName} | м. {d.Adress!.AdressCity}, вул. {d.Adress.AdressStreet}, {d.Adress.AdressHouse}");
    }


    static void CrudMenu(SampleContext db)
    {
        WriteLine("\n1. Кафедри | 2. Адреси | 3. Викладачі | 4. Курси | 5. Студенти");
        Write("Сутність: ");
        if (!int.TryParse(ReadLine(), out int entity)) return;

        WriteLine("1. Додати | 2. Змінити | 3. Видалити");
        Write("Дія: ");
        if (!int.TryParse(ReadLine(), out int action)) return;

        switch (entity)
        {
            case 1: // Department
                if (action == 1)
                {
                    Write("Назва: ");
                    db.Department.Add(new Department { DepartmentName = ReadLine() });
                }
                else if (action == 2)
                {
                    Write("ID: ");
                    var item = db.Department.Find(int.Parse(ReadLine()!));
                    if (item != null) { Write("Нова назва: "); item.DepartmentName = ReadLine(); }
                }
                else if (action == 3)
                {
                    Write("ID: ");
                    var item = db.Department.Find(int.Parse(ReadLine()!));
                    if (item != null) db.Department.Remove(item);
                }
                break;

            case 2: // Adress
                if (action == 1)
                {
                    Write("ID кафедри: "); int dId = int.Parse(ReadLine()!);
                    Write("Місто: "); string city = ReadLine()!;
                    Write("Вулиця: "); string street = ReadLine()!;
                    Write("Будинок: "); string house = ReadLine()!;
                    db.Adress.Add(new Adress { DepartmentId = dId, AdressCity = city, AdressStreet = street, AdressHouse = house });
                }
                else if (action == 2)
                {
                    Write("ID: ");
                    var item = db.Adress.Find(int.Parse(ReadLine()!));
                    if (item != null) { Write("Нове місто: "); item.AdressCity = ReadLine(); }
                }
                else if (action == 3)
                {
                    Write("ID: ");
                    var item = db.Adress.Find(int.Parse(ReadLine()!));
                    if (item != null) db.Adress.Remove(item);
                }
                break;

            case 3: // Teacher
                if (action == 1)
                {
                    Write("ID кафедри: "); int dId = int.Parse(ReadLine()!);
                    Write("Ім'я: "); string n = ReadLine()!;
                    Write("Прізвище: "); string ln = ReadLine()!;
                    db.Teacher.Add(new Teacher { DepartmentId = dId, TeacherName = n, TeacherLastName = ln });
                }
                else if (action == 2)
                {
                    Write("ID: ");
                    var item = db.Teacher.Find(int.Parse(ReadLine()!));
                    if (item != null) { Write("Нове прізвище: "); item.TeacherLastName = ReadLine(); }
                }
                else if (action == 3)
                {
                    Write("ID: ");
                    var item = db.Teacher.Find(int.Parse(ReadLine()!));
                    if (item != null) db.Teacher.Remove(item);
                }
                break;

            case 4: // Course
                if (action == 1)
                {
                    Write("Назва курсу: "); string n = ReadLine()!;
                    Write("ID викладача: "); int tId = int.Parse(ReadLine()!);
                    var teacher = db.Teacher.Find(tId);
                    db.Course.Add(new Course { CourseName = n, Teacher = teacher });
                }
                else if (action == 2)
                {
                    Write("ID: ");
                    var item = db.Course.Find(int.Parse(ReadLine()!));
                    if (item != null) { Write("Нова назва: "); item.CourseName = ReadLine(); }
                }
                else if (action == 3)
                {
                    Write("ID: ");
                    var item = db.Course.Find(int.Parse(ReadLine()!));
                    if (item != null) db.Course.Remove(item);
                }
                break;

            case 5: // Student
                if (action == 1)
                {
                    Write("Ім'я: "); string n = ReadLine()!;
                    Write("Прізвище: "); string ln = ReadLine()!;
                    db.Student.Add(new Student { Name = n, LastName = ln });
                }
                else if (action == 2)
                {
                    Write("ID: ");
                    var item = db.Student.Find(int.Parse(ReadLine()!));
                    if (item != null) { Write("Нове прізвище: "); item.LastName = ReadLine(); }
                }
                else if (action == 3)
                {
                    Write("ID: ");
                    var item = db.Student.Find(int.Parse(ReadLine()!));
                    if (item != null) db.Student.Remove(item);
                }
                break;
        }

        db.SaveChanges();
        WriteLine("Збережено.");
    }
}
