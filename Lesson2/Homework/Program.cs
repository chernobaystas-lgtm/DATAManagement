using Microsoft.EntityFrameworkCore;
using static System.Console;

namespace CodeFirst_EF2;

public class Homework
{
        public static void Main(string[] args)
    {
        var hw = new Homework();
        hw.RunAll();
    }
    
    // 1. Показати топ-5 країн за кількістю жителів
    public void ShowTop5CountriesByCitizens()
    {
        using var context = new SampleContext();
        WriteLine("\n=== 1. Топ-5 стран по количеству жителей ===");

        var top5 = (from c in context.Country
                    let citizens = c.Cities.Sum(city => city.Citizens)
                    orderby citizens descending
                    select new { c.Name, Citizens = citizens })
                   .Take(5)
                   .ToList();

        foreach (var item in top5)
        {
            WriteLine($"{item.Name} — {item.Citizens} жителей");
        }
    }

    // 2. Покажіть країну з найбільшою кількістю жителів
    public void ShowCountryWithMaxCitizens()
    {
        using var context = new SampleContext();
        WriteLine("\n=== 2. Страна с наибольшим количеством жителей ===");

        var maxCountry = (from c in context.Country
                          let citizens = c.Cities.Sum(city => city.Citizens)
                          orderby citizens descending
                          select new { c.Name, Citizens = citizens })
                         .FirstOrDefault();

        if (maxCountry != null)
            WriteLine($"{maxCountry.Name} ({maxCountry.Citizens} жителей)");
    }

    // 3. Покажіть країну з найменшою площею в Африці
    public void ShowSmallestCountryInAfrica()
    {
        using var context = new SampleContext();
        WriteLine("\n=== 3. Страна с наименьшей площадью в Африке ===");

        var smallestAfrica = (from c in context.Country
                              where c.Continent == Continent.Africa
                              orderby c.Area ascending
                              select new { c.Name, c.Area })
                             .FirstOrDefault();

        if (smallestAfrica != null)
            WriteLine($"{smallestAfrica.Name} — {smallestAfrica.Area} км²");
        else
            WriteLine("Стран из Африки в базе нет.");
    }

    // 4. Показати загальну кількість країн
    public void ShowTotalCountriesCount()
    {
        using var context = new SampleContext();
        WriteLine("\n=== 4. Общее количество стран ===");

        int count = context.Country.Count();
        WriteLine($"Всего стран в базе: {count}");
    }

    // 5. Показати частину світу з максимальною кількістю країн
    public void ShowContinentWithMaxCountries()
    {
        using var context = new SampleContext();
        WriteLine("\n=== 5. Часть света с максимальным количеством стран ===");

        var topContinent = (from c in context.Country
                            group c by c.Continent into g
                            orderby g.Count() descending
                            select new { Continent = g.Key, Count = g.Count() })
                           .FirstOrDefault();

        if (topContinent != null)
            WriteLine($"{topContinent.Continent} — {topContinent.Count} стран(ы)");
    }

    // 6. Показати кількість країн у кожній частині світу
    public void ShowCountriesCountPerContinent()
    {
        using var context = new SampleContext();
        WriteLine("\n=== 6. Количество стран в каждой части света ===");

        var stats = from c in context.Country
                    group c by c.Continent into g
                    select new { Continent = g.Key, Count = g.Count() };

        foreach (var item in stats)
        {
            WriteLine($"{item.Continent}: {item.Count}");
        }
    }

    // 7. Показати кількість жителів у кожній частині світу
    public void ShowCitizensPerContinent()
    {
        using var context = new SampleContext();
        WriteLine("\n=== 7. Количество жителей в каждой части света ===");

        // Сначала считаем жителей по каждой стране, затем группируем по континентам
        var stats = from c in context.Country
                    select new
                    {
                        c.Continent,
                        CountryCitizens = c.Cities.Sum(city => city.Citizens)
                    } into temp
                    group temp by temp.Continent into g
                    select new
                    {
                        Continent = g.Key,
                        TotalCitizens = g.Sum(x => x.CountryCitizens)
                    };

        foreach (var item in stats)
        {
            WriteLine($"{item.Continent}: {item.TotalCitizens} жителей");
        }
    }

    // ==========================================
    // ЗАВДАННЯ 2: Добавление, изменение и удаление (CRUD)
    // ==========================================

    // Добавление новой страны (Create)
    public void AddCountry(Country newCountry)
    {
        using var context = new SampleContext();
        context.Country.Add(newCountry);
        context.SaveChanges();
        WriteLine($"\n[ADD] Страна '{newCountry.Name}' успешно добавлена!");
    }

    // Изменение данных страны (Update)
    public void UpdateCountry(string countryName, string newPresident, double newArea)
    {
        using var context = new SampleContext();
        var country = context.Country.FirstOrDefault(c => c.Name == countryName);

        if (country == null)
        {
            WriteLine($"\n[UPDATE] Страна '{countryName}' не найдена.");
            return;
        }

        country.President = newPresident;
        country.Area = newArea;
        context.SaveChanges();
        WriteLine($"\n[UPDATE] Данные страны '{countryName}' обновлены (Президент: {newPresident}, Площадь: {newArea}).");
    }

    // Удаление страны и её городов (Delete)
    public void DeleteCountry(string countryName)
    {
        using var context = new SampleContext();
        var country = context.Country
            .Include(c => c.Cities) // Подгружаем города, чтобы удалить их вместе со страной
            .FirstOrDefault(c => c.Name == countryName);

        if (country == null)
        {
            WriteLine($"\n[DELETE] Страна '{countryName}' не найдена.");
            return;
        }

        context.City.RemoveRange(country.Cities);
        context.Country.Remove(country);
        context.SaveChanges();
        WriteLine($"\n[DELETE] Страна '{countryName}' и её города удалены из базы.");
    }

    // Метод для запуска всех проверок сразу
    public void RunAll()
    {
        // Проверяем Задание 1
        ShowTop5CountriesByCitizens();
        ShowCountryWithMaxCitizens();
        ShowSmallestCountryInAfrica();
        ShowTotalCountriesCount();
        ShowContinentWithMaxCountries();
        ShowCountriesCountPerContinent();
        ShowCitizensPerContinent();

        // Проверяем Задание 2 (Добавим вторую страну в Африке для наглядности, обновим и удалим)
        var tunisia = new Country
        {
            Name = "Tunisia",
            President = "Kais Saied",
            Capital = "Tunis",
            Area = 163610, // Меньше, чем у Египта (1 010 408)
            Continent = Continent.Africa,
            Cities = new List<City>
            {
                new City { Name = "Tunis", Mayor = "Souad Abderrahim", CityArea = 212, Citizens = 1050000 }
            }
        };

        AddCountry(tunisia);
        ShowSmallestCountryInAfrica(); // Теперь покажет Тунис вместо Египта!
        UpdateCountry("Tunisia", "New President", 164000);
        DeleteCountry("Tunisia"); // Удаляем за собой тестовую запись, чтобы база осталась чистой
    }
}
