using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirst_EF
{
    public class Customer
    {
        public int CustomerId { get; set; }
        [Column("FirstName")]
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public DateTime dateBD { get; set; }

        public virtual List<Order>? Orders { get; set; } = new();
    }

    public class Order
    {
        [Key]
        public int OrderNumber { get; set; }
        public string? ProductName { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int CustomerId { get; set; }
        public virtual Customer? Customer { get; set; }
    }

    public class SampleContext : DbContext
  {
      public SampleContext(){}

      public virtual DbSet<Customer> Customer{get; set;}

      public virtual DbSet<Order> Order{get; set;}

      protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    => optionsBuilder.UseSqlServer(
        "Server=localhost,1433;Database=CustomerAndOrders;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True;MultipleActiveResultSets=True;");

  }


}
