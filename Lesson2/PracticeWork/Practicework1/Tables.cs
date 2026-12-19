using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CodeFirst_EF2
{

public enum Continent
{
    Unknown = 0, // Значение по умолчанию, если регион не указан
    Europe,
    Asia,
    Africa,
    NorthAmerica,
    SouthAmerica,
    AustraliaAndOceania,
    Antarctica
}


public class Country
{
    [Key]
    public int CountryId { get; set; }

    public string? Name { get; set; }
    public string? President { get; set; }
    public string? Capital { get; set; }
    public double Area { get; set; }

    // Добавляем континент
    public Continent Continent { get; set; } = Continent.Unknown;

    // Вычисляемое свойство вместо хранения в БД
    public int CitiesCount => Cities?.Count ?? 0;

    // Навигационное свойство (здесь virtual уместен)
    public virtual List<City> Cities { get; set; } = new();
}

public class City
{
    [Key]
    public int CityId { get; set; }

    public string Name { get; set; } = "Without name";
    public string Mayor { get; set; } = "Without mayor";
    public double CityArea { get; set; } = 1.5; // in km²
    public int Citizens { get; set; }

    // Внешний ключ и ссылка на страну
    public int CountryId { get; set; }
    public virtual Country? Country { get; set; }
}


      public class SampleContext : DbContext
    {

        public virtual DbSet<Country> Country{get; set;}

        public virtual DbSet<City> City{get; set;}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
      => optionsBuilder.UseSqlServer(
          "Server=localhost,1433;Database=Country;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True;MultipleActiveResultSets=True;");

    }


}
