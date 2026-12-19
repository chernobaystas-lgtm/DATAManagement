using System.Globalization;
using Microsoft.EntityFrameworkCore;
using static System.Console;

namespace Homework;



class Program
{
    static void Main(string[] args)
    {
        OutputEncoding = System.Text.Encoding.UTF8;
        InputEncoding = System.Text.Encoding.UTF8;

        try
        {
            using GamesContext db = new();

            // Применяем все созданные миграции перед обращением к таблицам.
            db.Database.Migrate();
            SeedDatabase(db);

            while (true)
            {
                PrintMenu();
                Write("\nОберіть пункт меню: ");

                if (!int.TryParse(ReadLine(), out int choice))
                {
                    WriteLine("Введіть коректне число.");
                    continue;
                }

                switch (choice)
                {
                    case 1: ShowAllGames(db); break;
                    // Завдання 1: пошук
                    case 2: SearchByName(db); break;
                    case 3: SearchByStudio(db); break;
                    case 4: SearchByStudioAndName(db); break;
                    case 5: SearchByGenre(db); break;
                    case 6: SearchByYear(db); break;
                    // Завдання 2: фільтри та статистика
                    case 7: ShowSingleplayerGames(db); break;
                    case 8: ShowMultiplayerGames(db); break;
                    case 9: ShowMaxSoldGame(db); break;
                    case 10: ShowTop3LeastPopularGames(db); break;
                    // Завдання 3: CRUD
                    case 11: AddGame(db); break;
                    case 12: UpdateGame(db); break;
                    case 13: DeleteGame(db); break;
                    case 0: return;
                    default: WriteLine("Такого пункту немає в меню."); break;
                }
            }
        }
        catch (Exception ex)
        {
            WriteLine("\nСталася помилка:");
            WriteLine(ex.Message);
        }
    }

    static void PrintMenu()
    {
        WriteLine("\n================ МЕНЮ ІГОР ================");
        WriteLine("1.  Показати всі ігри");
        WriteLine("--- Завдання 1: Пошук ---");
        WriteLine("2.  Пошук інформації за назвою гри");
        WriteLine("3.  Пошук ігор за назвою студії");
        WriteLine("4.  Пошук інформації за назвою студії та гри");
        WriteLine("5.  Пошук ігор за стилем");
        WriteLine("6.  Пошук ігор за роком релізу");
        WriteLine("--- Завдання 2: Фільтри та статистика ---");
        WriteLine("7.  Відобразити всі однокористувацькі ігри");
        WriteLine("8.  Відобразити всі багатокористувацькі ігри");
        WriteLine("9.  Показати гру з максимальною кількістю проданих копій");
        WriteLine("10. Відобразити Топ-3 найнепопулярніших ігор");
        WriteLine("--- Завдання 3: Управління (CRUD) ---");
        WriteLine("11. Додати нову гру");
        WriteLine("12. Змінити дані в існуючій грі");
        WriteLine("13. Видалити гру");
        WriteLine("0.  Вихід");
    }

    static void SeedDatabase(GamesContext db)
    {
        if (db.Games.Any())
            return;

        db.Games.AddRange(new List<Game>
        {
            new() { Name = "The Witcher 3", Studio = "CD Projekt Red", Genre = "RPG", ReleaseDate = new DateTime(2015, 5, 19), Mode = GameMode.Singleplayer, CopiesSold = 50_000_000 },
            new() { Name = "Cyberpunk 2077", Studio = "CD Projekt Red", Genre = "RPG", ReleaseDate = new DateTime(2020, 12, 10), Mode = GameMode.Singleplayer, CopiesSold = 30_000_000 },
            new() { Name = "Counter-Strike 2", Studio = "Valve", Genre = "Shooter", ReleaseDate = new DateTime(2023, 9, 27), Mode = GameMode.Multiplayer, CopiesSold = 45_000_000 },
            new() { Name = "Dota 2", Studio = "Valve", Genre = "MOBA", ReleaseDate = new DateTime(2013, 7, 9), Mode = GameMode.Multiplayer, CopiesSold = 38_000_000 },
            new() { Name = "Baldur's Gate 3", Studio = "Larian Studios", Genre = "RPG", ReleaseDate = new DateTime(2023, 8, 3), Mode = GameMode.Multiplayer, CopiesSold = 15_000_000 },
            new() { Name = "Hollow Knight", Studio = "Team Cherry", Genre = "Metroidvania", ReleaseDate = new DateTime(2017, 2, 24), Mode = GameMode.Singleplayer, CopiesSold = 5_000_000 }
        });

        db.SaveChanges();
    }

    static void PrintList(IEnumerable<Game> games)
    {
        List<Game> list = games.ToList();

        if (list.Count == 0)
        {
            WriteLine("Ігор не знайдено.");
            return;
        }

        foreach (Game game in list)
            WriteLine(game);
    }

    static void ShowAllGames(GamesContext db)
    {
        WriteLine("\n--- УСІ ІГРИ ---");
        PrintList(db.Games.OrderBy(g => g.Id));
    }

    // ==================== ЗАВДАННЯ 1 ====================

    static void SearchByName(GamesContext db)
    {
        Write("Введіть назву гри: ");
        string name = (ReadLine() ?? string.Empty).Trim();
        PrintList(db.Games.Where(g => g.Name.Contains(name)));
    }

    static void SearchByStudio(GamesContext db)
    {
        Write("Введіть назву студії: ");
        string studio = (ReadLine() ?? string.Empty).Trim();
        PrintList(db.Games.Where(g => g.Studio.Contains(studio)));
    }

    static void SearchByStudioAndName(GamesContext db)
    {
        Write("Введіть назву студії: ");
        string studio = (ReadLine() ?? string.Empty).Trim();
        Write("Введіть назву гри: ");
        string name = (ReadLine() ?? string.Empty).Trim();

        PrintList(db.Games.Where(g => g.Studio.Contains(studio) && g.Name.Contains(name)));
    }

    static void SearchByGenre(GamesContext db)
    {
        Write("Введіть стиль (жанр) гри: ");
        string genre = (ReadLine() ?? string.Empty).Trim();
        PrintList(db.Games.Where(g => g.Genre.Contains(genre)));
    }

    static void SearchByYear(GamesContext db)
    {
        Write("Введіть рік релізу: ");

        if (!int.TryParse(ReadLine(), out int year))
        {
            WriteLine("Некоректний рік.");
            return;
        }

        PrintList(db.Games.Where(g => g.ReleaseDate.Year == year));
    }

    // ==================== ЗАВДАННЯ 2 ====================

    static void ShowSingleplayerGames(GamesContext db)
    {
        WriteLine("\n--- ОДНОКОРИСТУВАЦЬКІ ІГРИ ---");
        PrintList(db.Games.Where(g => g.Mode == GameMode.Singleplayer));
    }

    static void ShowMultiplayerGames(GamesContext db)
    {
        WriteLine("\n--- БАГАТОКОРИСТУВАЦЬКІ ІГРИ ---");
        PrintList(db.Games.Where(g => g.Mode == GameMode.Multiplayer));
    }

    static void ShowMaxSoldGame(GamesContext db)
    {
        WriteLine("\n--- ГРА З МАКСИМАЛЬНОЮ КІЛЬКІСТЮ ПРОДАНИХ КОПІЙ ---");

        if (!db.Games.Any())
        {
            WriteLine("База даних порожня.");
            return;
        }

        long maxCopies = db.Games.Max(g => g.CopiesSold);
        PrintList(db.Games.Where(g => g.CopiesSold == maxCopies));
    }

    static void ShowTop3LeastPopularGames(GamesContext db)
    {
        WriteLine("\n--- ТОП-3 НАЙНЕПОПУЛЯРНІШИХ ІГОР ---");
        var result = db.Games
            .OrderBy(g => g.CopiesSold)
            .ThenBy(g => g.Name)
            .Take(3);

        PrintList(result);
    }

    // ==================== ЗАВДАННЯ 3 ====================

    static void AddGame(GamesContext db)
    {
        Write("Назва нової гри: ");
        string name = (ReadLine() ?? string.Empty).Trim();
        Write("Студія-розробник: ");
        string studio = (ReadLine() ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(studio))
        {
            WriteLine("Назва гри та студія не можуть бути порожніми.");
            return;
        }

        bool exists = db.Games.Any(g =>
            g.Name.ToLower() == name.ToLower() &&
            g.Studio.ToLower() == studio.ToLower());

        if (exists)
        {
            WriteLine("Помилка: Така гра від цієї студії вже існує в базі даних!");
            return;
        }

        Write("Стиль (жанр): ");
        string genre = (ReadLine() ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(genre))
        {
            WriteLine("Жанр не може бути порожнім.");
            return;
        }

        Write("Дата релізу (рррр-мм-дд): ");
        string dateText = ReadLine() ?? string.Empty;
        if (!DateTime.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime releaseDate))
        {
            WriteLine("Некоректна дата. Використовуйте формат рррр-мм-дд, наприклад 2024-05-21.");
            return;
        }

        Write("Режим гри (1 - Однокористувацький, 2 - Багатокористувацький): ");
        if (!int.TryParse(ReadLine(), out int modeInt) || (modeInt != 1 && modeInt != 2))
        {
            WriteLine("Некоректний режим гри.");
            return;
        }

        Write("Кількість проданих копій: ");
        if (!long.TryParse(ReadLine(), out long copies) || copies < 0)
        {
            WriteLine("Некоректна кількість копій.");
            return;
        }

        db.Games.Add(new Game
        {
            Name = name,
            Studio = studio,
            Genre = genre,
            ReleaseDate = releaseDate,
            Mode = (GameMode)modeInt,
            CopiesSold = copies
        });

        db.SaveChanges();
        WriteLine("Гру успішно додано до бази даних!");
    }

    static void UpdateGame(GamesContext db)
    {
        ShowAllGames(db);
        Write("\nВведіть ID гри для редагування: ");

        if (!int.TryParse(ReadLine(), out int id))
        {
            WriteLine("Некоректний ID.");
            return;
        }

        Game? game = db.Games.FirstOrDefault(g => g.Id == id);
        if (game == null)
        {
            WriteLine("Гру з таким ID не знайдено.");
            return;
        }

        WriteLine("Залиште поле порожнім і натисніть Enter, якщо не хочете змінювати параметр.");

        Write($"Нова назва ({game.Name}): ");
        string? newName = ReadLine();
        if (!string.IsNullOrWhiteSpace(newName))
            game.Name = newName.Trim();

        Write($"Нова студія ({game.Studio}): ");
        string? newStudio = ReadLine();
        if (!string.IsNullOrWhiteSpace(newStudio))
            game.Studio = newStudio.Trim();

        Write($"Новий стиль ({game.Genre}): ");
        string? newGenre = ReadLine();
        if (!string.IsNullOrWhiteSpace(newGenre))
            game.Genre = newGenre.Trim();

        Write($"Нова дата релізу ({game.ReleaseDate:yyyy-MM-dd}): ");
        string? newDateText = ReadLine();
        if (!string.IsNullOrWhiteSpace(newDateText))
        {
            if (DateTime.TryParseExact(newDateText, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime newDate))
            {
                game.ReleaseDate = newDate;
            }
            else
            {
                WriteLine("Некоректна дата. Дату залишено без змін.");
            }
        }

        Write($"Новий режим [1 - Однокористувацький, 2 - Багатокористувацький] ({(int)game.Mode}): ");
        string? newModeText = ReadLine();
        if (!string.IsNullOrWhiteSpace(newModeText))
        {
            if (int.TryParse(newModeText, out int mode) && (mode == 1 || mode == 2))
                game.Mode = (GameMode)mode;
            else
                WriteLine("Некоректний режим. Режим залишено без змін.");
        }

        Write($"Нова кількість проданих копій ({game.CopiesSold}): ");
        string? newCopiesText = ReadLine();
        if (!string.IsNullOrWhiteSpace(newCopiesText))
        {
            if (long.TryParse(newCopiesText, out long newCopies) && newCopies >= 0)
                game.CopiesSold = newCopies;
            else
                WriteLine("Некоректна кількість. Значення залишено без змін.");
        }

        db.SaveChanges();
        WriteLine("Дані гри успішно оновлено!");
    }

    static void DeleteGame(GamesContext db)
    {
        Write("Введіть точну назву гри для видалення: ");
        string name = (ReadLine() ?? string.Empty).Trim();
        Write("Введіть точну назву студії: ");
        string studio = (ReadLine() ?? string.Empty).Trim();

        Game? game = db.Games.FirstOrDefault(g =>
            g.Name.ToLower() == name.ToLower() &&
            g.Studio.ToLower() == studio.ToLower());

        if (game == null)
        {
            WriteLine("Гру з такою назвою та студією не знайдено.");
            return;
        }

        WriteLine($"\nЗнайдено гру: {game}");
        Write("Ви впевнені, що хочете видалити цю гру? (так/ні або y/n): ");
        string confirmation = (ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

        if (confirmation == "так" || confirmation == "y" || confirmation == "yes" || confirmation == "да")
        {
            db.Games.Remove(game);
            db.SaveChanges();
            WriteLine("Гру видалено з бази даних.");
        }
        else
        {
            WriteLine("Видалення скасовано.");
        }
    }
}
