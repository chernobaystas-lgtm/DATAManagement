using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace My_Rozetka.Models
{


public enum EmployeeRole
{
    Cashier = 1,          // Кассир
    SalesConsultant = 2,  // Продавец-консультант
    SecurityGuard = 3,    // Охранник
    Storekeeper = 4,      // Кладовщик (работник склада)
    ShiftManager = 5,     // Менеджер смены
    Administrator = 6,    // Администратор
    Director = 7          // Директор
}

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "None";
    public string LastName { get; set; } = "None";
    public string MiddleName { get; set; } = "None";

    public string Login { get; set; } = "Login";
    public string Password { get; set; } = "Password";
    public string PhoneNumber { get; set; } = "+380000000000";
    public DateOnly DateOfBirth { get; set; }

    public EmployeeRole Position { get; set; } = EmployeeRole.SalesConsultant;
    public decimal Salary { get; set; } = 15000m;
    public DateOnly HireDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public string Department { get; set; } = "Sales Hall";
    public string Shift { get; set; } = "Day";
    public bool IsActive { get; set; } = true;

    public override string ToString()
    {
        return $"[{Id}] {LastName} {Name} {MiddleName} | Должность: {Position} ({Department}) | " +
               $"ЗП: {Salary:N0} | Смена: {Shift} | Тел: {PhoneNumber} | С: {HireDate:yyyy-MM-dd}";
    }
}


}