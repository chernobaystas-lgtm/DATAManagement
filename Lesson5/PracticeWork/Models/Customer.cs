using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace My_Rozetka.Models
{

public enum LoyaltyLevel
{
    Regular = 0,
    Silver = 1,
    Gold = 2,
    Platinum = 3
}

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "None";
    public string LastName { get; set; } = "None";
    public string MiddleName { get; set; } = "None";

    public string Login { get; set; } = "Login";
    public string Password { get; set; } = "Password";

    public string Email { get; set; } = "user@example.com";
    public string PhoneNumber { get; set; } = "+380000000000";
    public string DeliveryAddress { get; set; } = "Not specified";

    public DateOnly DateOfBirth { get; set; }
    public DateTime RegistrationDate { get; set; } = DateTime.Now;

    public bool Vip { get; set; }
    public LoyaltyLevel Loyalty { get; set; } = LoyaltyLevel.Regular;
    public int BonusPoints { get; set; } = 0;

    // Если позже добавишь заказы (связь 1-ко-многим)
    // public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public override string ToString()
    {
        return $"[{Id}] {LastName} {Name} {MiddleName} | Login: {Login} | " +
               $"Tel: {PhoneNumber} | Email: {Email} | VIP: {(Vip ? "Yes" : "No")} ({Loyalty}) | " +
               $"Bonuses: {BonusPoints} | DOB: {DateOfBirth:yyyy-MM-dd}";
    }
}


public class Supplier : Customer
  {

    public string Company { get; set; } = "None";


    public string SupplierCompany { get; set; } = "None";

    public string Office { get; set; } = "None";

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

  }

}