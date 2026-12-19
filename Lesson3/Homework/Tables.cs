using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Homework;

public enum GameMode
{
    Singleplayer = 1,
    Multiplayer = 2
}

public class Game
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Studio { get; set; } = null!;
    public string Genre { get; set; } = null!;
    public DateTime ReleaseDate { get; set; }

    // Вот этих двух свойств сейчас не хватает в твоём классе Game:
    public GameMode Mode { get; set; }
    public long CopiesSold { get; set; }
}

public class GamesContext : DbContext
{
    public GamesContext() { }

    public virtual DbSet<Game> Games { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost,1433;Database=GamesDB;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True;"
            );
        }
    }
}
