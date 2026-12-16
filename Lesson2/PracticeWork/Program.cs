/* using System;
using Microsoft.EntityFrameworkCore;

namespace PracticeWork;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Программа запустилась!");

        try
        {
            using (AppDbContext db = new AppDbContext())
            {
                Console.WriteLine("Контекст создан!");
                Console.WriteLine("Проверяем подключение...");

                bool result = db.Database.CanConnect();

                if (result)
                {
                    Console.WriteLine("УСПЕХ! Подключение работает!");
                }
                else
                {
                    Console.WriteLine("Не удалось подключиться!");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Произошла ошибка:");
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine("Программа завершена!");
    }
}

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost,1433;Database=Library;User Id=Mark;Password=StrongP@ss2026!;TrustServerCertificate=True;Connect Timeout=5;"
        );
    }
} */