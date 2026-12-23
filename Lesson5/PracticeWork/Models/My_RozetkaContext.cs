using Microsoft.EntityFrameworkCore;

namespace My_Rozetka.Models
{
  public class MobileContext : DbContext
  {
    public MobileContext()
    {
      try
      {
        bool deleted = Database.EnsureDeleted();
        Console.WriteLine($"БД видалена: {deleted}");
      }
      catch (Exception ex)
      {
        Console.WriteLine("ПОМИЛКА ВИДАЛЕННЯ:");
        Console.WriteLine(ex.ToString());
        throw;
      }

      try
      {
        bool created = Database.EnsureCreated();
        Console.WriteLine($"БД створена: {created}");
      }
      catch (Exception ex)
      {
        Console.WriteLine("ПОМИЛКА СТВОРЕННЯ:");
        Console.WriteLine(ex.ToString());
        throw;
      }
    }

    public virtual DbSet<Product> Products { get; set; }
    public virtual DbSet<Book> Books { get; set; }
    public virtual DbSet<Clothing> Clothings { get; set; }
    public virtual DbSet<Technique> Techniques { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }
    public virtual DbSet<Supplier> Suppliers { get; set; }
    public virtual DbSet<Employee> Employees { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

    => optionsBuilder.UseSqlServer
    ("Server=localhost,1433;Database=InternetShop_Lesson5;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True;MultipleActiveResultSets=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<Customer>().ToTable("Customers").UseTpcMappingStrategy();

      modelBuilder.Entity<Employee>().ToTable("Employees").UseTpcMappingStrategy();

      modelBuilder.Entity<Product>().ToTable("Products").UseTpcMappingStrategy();
    }

  }
}


// 2. TPH (Table-Per-Hierarchy)
/*
modelBuilder.Entity<Product>().ToTable("Products").UseTphMappingStrategy();
modelBuilder.Entity<Customer>().ToTable("Customers").UseTphMappingStrategy();
modelBuilder.Entity<Employee>().ToTable("Employees");
*/

// 3. TPT (Table-Per-Type)
/*
modelBuilder.Entity<Product>().ToTable("Products").UseTptMappingStrategy();
modelBuilder.Entity<Book>().ToTable("Books");
modelBuilder.Entity<Clothing>().ToTable("Clothings");
modelBuilder.Entity<Technique>().ToTable("Techniques");

modelBuilder.Entity<Customer>().ToTable("Customers").UseTptMappingStrategy();
modelBuilder.Entity<Supplier>().ToTable("Suppliers");
modelBuilder.Entity<Employee>().ToTable("Employees");
*/
