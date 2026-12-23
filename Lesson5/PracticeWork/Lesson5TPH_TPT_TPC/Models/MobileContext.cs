using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson5TPH_TPT_TPC.Models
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

        public virtual DbSet<Phone> Phones { get; set; }
        public virtual DbSet<Smartphone> Smarts { get; set; }
        public virtual DbSet<Device> Devices { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        => optionsBuilder.UseSqlServer
        ("Server=localhost,1433;Database=SmartPhones_TPT;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True;MultipleActiveResultSets=True;");

    }
}
