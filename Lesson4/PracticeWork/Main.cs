using System;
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

        using (SampleContext db = new SampleContext())
        {
          db.Database.EnsureDeleted();
          db.Database.EnsureCreated();


            if (!db.Department.Any())
            {
                var deptIt = new Department
                {
                    DepartmentName = "Кафедра програмної інженерії",
                    Adress = new Adress
                    {
                        AdressCity = "Київ",
                        AdressStreet = "Хрещатик",
                        AdressHouse = "15"
                    }
                };

                var deptMath = new Department
                {
                    DepartmentName = "Кафедра вищої математики",
                    Adress = new Adress
                    {
                        AdressCity = "Львів",
                        AdressStreet = "Університетська",
                        AdressHouse = "1"
                    }
                };

                var teacher1 = new Teacher { TeacherName = "Олександр", TeacherLastName = "Коваленко" };
                var teacher2 = new Teacher { TeacherName = "Ірина", TeacherLastName = "Мельник" };
                var teacher3 = new Teacher { TeacherName = "Дмитро", TeacherLastName = "Бондаренко" };

                deptIt.Teachers.Add(teacher1);
                deptIt.Teachers.Add(teacher2);
                deptMath.Teachers.Add(teacher3);

                var courseCSharp = new Course { CourseName = "C# та Entity Framework", Teacher = teacher1 };
                var courseSql = new Course { CourseName = "Бази даних та SQL", Teacher = teacher1 };
                var courseWeb = new Course { CourseName = "Веб-розробка", Teacher = teacher2 };
                var courseAlg = new Course { CourseName = "Лінійна алгебра", Teacher = teacher3 };

                var student1 = new Student
                {
                    Name = "Максим",
                    LastName = "Шевченко",
                    Courses = new List<Course> { courseCSharp, courseSql, courseAlg }
                };

                var student2 = new Student
                {
                    Name = "Анна",
                    LastName = "Ткаченко",
                    Courses = new List<Course> { courseCSharp, courseWeb }
                };

                var student3 = new Student
                {
                    Name = "Артем",
                    LastName = "Кравчук",
                    Courses = new List<Course> { courseSql, courseAlg }
                };

                db.Department.AddRange(deptIt, deptMath);
                db.Student.AddRange(student1, student2, student3);
                db.SaveChanges();

                WriteLine("База данных успешно заполнена тестовыми данными!\n");
            }

            var students = db.Student
                .Include(s => s.Courses)
                .ThenInclude(c => c.Teacher)
                .ToList();

            foreach (var st in students)
            {
                WriteLine($"Студент: {st.Name} {st.LastName}");
                foreach (var c in st.Courses)
                {
                    WriteLine($"  -> Курс: {c.CourseName} (Викладач: {c.Teacher?.TeacherName} {c.Teacher?.TeacherLastName})");
                }
            }
        }
    }
}

