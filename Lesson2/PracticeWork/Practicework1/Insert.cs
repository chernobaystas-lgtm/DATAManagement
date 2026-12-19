using Microsoft.EntityFrameworkCore;

namespace CodeFirst_EF2;
public static class DbSeeder // <-- 1. Оборачиваем метод в класс
{public static void SeedDatabase(SampleContext db)

{
    // Проверяем, пустая ли база, чтобы не дублировать записи при перезапуске
    if (db.Country.Any()) return;


    var countries = new List<Country>
    {
        new Country
        {
            Name = "Ukraine", // Есть и 'a', и 'u', Европа
            President = "Volodymyr Zelenskyy",
            Capital = "Kyiv",
            Area = 603550,
            Continent = Continent.Europe,
            Cities = new List<City>
            {
                new City { Name = "Kyiv", Mayor = "Vitali Klitschko", CityArea = 839, Citizens = 2950000 },
                new City { Name = "Lviv", Mayor = "Andriy Sadovyi", CityArea = 149, Citizens = 717000 }
            }
        },
        new Country
        {
            Name = "Lithuania", // Есть и 'a', и 'u', Европа
            President = "Gitanas Nausėda",
            Capital = "Vilnius",
            Area = 65300,
            Continent = Continent.Europe,
            Cities = new List<City>
            {
                new City { Name = "Vilnius", Mayor = "Valdas Benkunskas", CityArea = 401, Citizens = 602000 },
                new City { Name = "Klaipėda", Mayor = "Arvydas Vaitkus", CityArea = 98, Citizens = 160000 }
            }
        },
        new Country
        {
            Name = "Australia", // Есть и 'a', и 'u', Австралия и Океания
            President = "Anthony Albanese (PM)",
            Capital = "Canberra",
            Area = 7688287,
            Continent = Continent.AustraliaAndOceania,
            Cities = new List<City>
            {
                new City { Name = "Canberra", Mayor = "Andrew Barr", CityArea = 814, Citizens = 460000 },
                new City { Name = "Sydney", Mayor = "Clover Moore", CityArea = 12368, Citizens = 5300000 }
            }
        },
        new Country
        {
            Name = "Poland", // Только 'a', Европа
            President = "Andrzej Duda",
            Capital = "Warsaw",
            Area = 312696,
            Continent = Continent.Europe,
            Cities = new List<City>
            {
                new City { Name = "Warsaw", Mayor = "Rafał Trzaskowski", CityArea = 517, Citizens = 1860000 }
            }
        },
        new Country
        {
            Name = "Peru", // Только 'u', Южная Америка
            President = "Dina Boluarte",
            Capital = "Lima",
            Area = 1285216,
            Continent = Continent.SouthAmerica,
            Cities = new List<City>
            {
                new City { Name = "Lima", Mayor = "Rafael López Aliaga", CityArea = 2672, Citizens = 10000000 }
            }
        },
        new Country
        {
            Name = "Japan", // Только 'a', Азия
            President = "Shigeru Ishiba (PM)",
            Capital = "Tokyo",
            Area = 377975,
            Continent = Continent.Asia,
            Cities = new List<City>
            {
                new City { Name = "Tokyo", Mayor = "Yuriko Koike", CityArea = 2194, Citizens = 14000000 }
            }
        },
        new Country
        {
            Name = "Egypt", // Нет ни 'a', ни 'u', Африка
            President = "Abdel Fattah el-Sisi",
            Capital = "Cairo",
            Area = 1010408,
            Continent = Continent.Africa,
            Cities = new List<City>
            {
                new City { Name = "Cairo", Mayor = "Ibrahim Saber", CityArea = 3085, Citizens = 10200000 }
            }
        }
    };

     db.Country.AddRange(countries);
    db.SaveChanges();
    Console.WriteLine("База успешно заполнена!");
}
}




/* using var db = new SampleContext();
DbSeeder.SeedDatabase(db); */



// для вызова