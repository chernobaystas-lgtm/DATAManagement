namespace Homework;

using Microsoft.Data.SqlClient;
using static System.Console;
using System.Data;
using CodeFirst_EF2;



class Program
{
    static void Main(string[] args)
    {
        OutputEncoding = System.Text.Encoding.UTF8;
        SqlProgram sqlProgram = new SqlProgram();

       sqlProgram.ShowCapitals();

    }
}

class SqlProgram
{
    SqlConnection? conn = null;

    public SqlProgram()
    {
        string ConStr = "Server=localhost,1433;Database=Country;User Id=sa;Password=YourStrongPassword123!;TrustServerCertificate=True;MultipleActiveResultSets=True;";
        conn = new SqlConnection(ConStr);
    }

    public bool IsConnected() => conn?.State == ConnectionState.Open;

    private bool CheckConnection(string prompt = "First connect to the database (Option 1)!")
    {
        if (conn?.State != ConnectionState.Open)
        {
            WriteLine(prompt);
            return false;
        }
        return true;
    }

    public void Connect()
    {
        if (conn?.State == ConnectionState.Open)
        {
            WriteLine("You are already connected!");
            return;
        }

        try
        {
            conn?.Open();
            if (conn?.State == ConnectionState.Open)
            {
                WriteLine("Connected successfully!");
                WriteLine($"Connected to database: {conn.Database}");
                WriteLine($"Server: {conn.DataSource}, Version: {conn.ServerVersion}");
                WriteLine($"State: {conn.State}");
            }
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }

    public void Disconnect()
    {
        if (!CheckConnection("You already not there (On Server)")) return;

        try
        {
            conn?.Close();
            WriteLine("Disconnected from the server.");
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }

    public void ShowEverythingAboutCountries()
{
    using (SampleContext context = new SampleContext())
    {
        WriteLine("=== 1. Вся информация о странах ===");

        var query1 = from c in context.Country
                     select new
                     {
                         c.Name,
                         c.Capital,
                         c.Area,
                         c.Continent,
                         Citizens = c.Cities.Sum(city => city.Citizens) // Считаем жителей всех городов страны
                     };

        foreach (var item in query1)
        {
            WriteLine($"{item.Name} | Столица: {item.Capital} | Площадь: {item.Area} км² | Часть света: {item.Continent} | Жителей: {item.Citizens}");
        }
    }
}


public void ShowCapitals()
    {
            using (SampleContext context = new SampleContext())
    {
        WriteLine("=== 2. Вся информация о столицах ===");

        var query1 = from c in context.Country
                     select new
                     {
                         c.Name,
                         c.Capital,
                     };

        foreach (var item in query1)
        {
            WriteLine($"{item.Name} | Столица: {item.Capital}");
        }
    }
    }


// 3. Відображати назви всіх європейських країн
public void ShowEuropeanCountries()
{
    using (SampleContext context = new SampleContext())
    {
        WriteLine("\n=== 3. Европейские страны ===");

        var query = from c in context.Country
                    where c.Continent == Continent.Europe
                    select c.Name;

        foreach (var name in query)
        {
            WriteLine(name);
        }
    }
}

// 4. Покажіть усі країни, у назвах яких є літери a, u
public void ShowCountriesWithLettersAU()
{
    using (SampleContext context = new SampleContext())
    {
        WriteLine("\n=== 4. Страны с буквами 'a' и 'u' в названии ===");

        var query = from c in context.Country
                    where c.Name != null
                          && c.Name.ToLower().Contains("a")
                          && c.Name.ToLower().Contains("u")
                    select c.Name;

        foreach (var name in query)
        {
            WriteLine(name);
        }
    }
}

// 5. Відображати назви країн, територія яких знаходиться в межах зазначеного діапазону
public void ShowCountriesByAreaRange(double minArea, double maxArea)
{
    using (SampleContext context = new SampleContext())
    {
        WriteLine($"\n=== 5. Страны с площадью от {minArea} до {maxArea} км² ===");

        var query = from c in context.Country
                    where c.Area >= minArea && c.Area <= maxArea
                    select c.Name;

        foreach (var name in query)
        {
            WriteLine(name);
        }
    }
}

// 6. Відображати назви країн з кількістю жителів більше зазначеної
public void ShowCountriesByMinCitizens(int minCitizens)
{
    using (SampleContext context = new SampleContext())
    {
        WriteLine($"\n=== 6. Страны с населением больше {minCitizens} ===");

        var query = from c in context.Country
                    where c.Cities.Sum(city => city.Citizens) > minCitizens
                    select c.Name;

        foreach (var name in query)
        {
            WriteLine(name);
        }
    }
}



}