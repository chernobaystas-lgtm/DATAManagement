using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirst_EF2
{
    public class Student
    {
        public int StudentId { get; set; }
        public string? Name { get; set; }
        public string? LastName { get; set; }

        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    }

    public class Course
    {
        [Key]
        public int CourseID{ get; set; }
        public string? CourseName { get; set; }
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();

        public virtual Teacher? Teacher { get; set; }


    }


    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        public string? TeacherName { get; set; }
        public string? TeacherLastName { get; set; }
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

        public int DepartmentId { get; set; }

    }

    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();

        public virtual Adress? Adress { get; set; }

    }

    public class Adress
    {
        [Key]
        public int AdressID { get; set; }
        public string? AdressCity { get; set; }

        public string? AdressStreet { get; set; }
        [Column("Number of house")]
        public string? AdressHouse { get; set; }
        public int DepartmentId { get; set; }
        public virtual Department? Department { get; set; }
    }



    public class SampleContext : DbContext
  {
      public SampleContext(){}

      public virtual DbSet<Student> Student{get; set;}

      public virtual DbSet<Course> Course{get; set;}

public virtual DbSet<Teacher> Teacher { get; set; }
public virtual DbSet<Department> Department { get; set; }
public virtual DbSet<Adress> Adress { get; set; }


      protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    => optionsBuilder.UseSqlServer(
        "Server=localhost,1433;Database=MINIAcademy;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True;MultipleActiveResultSets=True;");

  }


}
