namespace Homework;

using Microsoft.Data.SqlClient;
using static System.Console;
using System.Data;

class Program
{
    static void Main(string[] args)
    {
        OutputEncoding = System.Text.Encoding.UTF8;
        int choose;
        SqlProgram sqlProgram = new SqlProgram();

        while (true)
        {
            PrintMenu();
            Write("\nChoose your option: ");
            if (!int.TryParse(ReadLine(), out choose))
            {
                WriteLine("Please enter a valid number.");
                continue;
            }

            switch (choose)
            {
                case 1:
                    sqlProgram.Connect();
                    break;
                case 2:
                    sqlProgram.Disconnect();
                    break;
                case 3:
                    sqlProgram.ShowAllProducts();
                    break;
                case 4:
                    sqlProgram.ShowAllCategories();
                    break;
                case 5:
                    sqlProgram.ShowAllManufacturers();
                    break;
                case 6:
                    sqlProgram.ShowProductWithMaxQuantity();
                    break;
                case 7:
                    sqlProgram.ShowProductWithMinCostPrice();
                    break;
                case 0:
                    if (sqlProgram.IsConnected())
                    {
                        sqlProgram.Disconnect();
                    }
                    return;
                default:
                    WriteLine("Такого пункта нет в меню.");
                    break;
            }
        }
    }

    static void PrintMenu()
    {
        WriteLine("\n--- MENU ---");
        WriteLine("1. Open Server");
        WriteLine("2. Close Server");
        WriteLine("3. Show all products info");
        WriteLine("4. Show all product types (Categories)");
        WriteLine("5. Show all suppliers (Manufacturers)");
        WriteLine("6. Show product with maximum quantity");
        WriteLine("7. Show product with minimum cost price");
        WriteLine("0. Exit");
    }
}

class SqlProgram
{
    SqlConnection? conn = null;

    public SqlProgram()
    {
        string ConStr = @"Server=localhost,1433; Database=Warehouse; User ID=sa; Password=YourStrongPassword123!; TrustServerCertificate=True;";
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

    // 1. Отображение всей информации о товаре
    public void ShowAllProducts()
    {
        if (!CheckConnection()) return;

        string query = @"
            SELECT p.Id, p.Name, c.Name AS CategoryName, m.Name AS ManufactureName,
                   p.Quantity, p.CostPrice, p.Price, p.SupplyDate
            FROM dbo.Product p
            JOIN dbo.Category c ON p.CategoryId = c.Id
            JOIN dbo.Manufacture m ON p.ManufactureId = m.Id;";

        try
        {
            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            WriteLine("\n--- ALL PRODUCTS ---");
            while (reader.Read())
            {
                WriteLine($"ID: {reader["Id"]} | {reader["Name"]} | Type: {reader["CategoryName"]} | " +
                          $"Supplier: {reader["ManufactureName"]} | Qty: {reader["Quantity"]} | " +
                          $"Cost: {reader["CostPrice"]} | Price: {reader["Price"]} | " +
                          $"Date: {((DateTime)reader["SupplyDate"]):yyyy-MM-dd}");
            }
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }

    // 2. Отображение всех типов товаров
    public void ShowAllCategories()
    {
        if (!CheckConnection()) return;

        string query = "SELECT Id, Name FROM dbo.Category;";

        try
        {
            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            WriteLine("\n--- ALL PRODUCT TYPES ---");
            while (reader.Read())
            {
                WriteLine($"ID: {reader["Id"]} | Type: {reader["Name"]}");
            }
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }

    // 3. Отображение всех поставщиков
    public void ShowAllManufacturers()
    {
        if (!CheckConnection()) return;

        string query = "SELECT Id, Name FROM dbo.Manufacture;";

        try
        {
            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            WriteLine("\n--- ALL SUPPLIERS ---");
            while (reader.Read())
            {
                WriteLine($"ID: {reader["Id"]} | Supplier: {reader["Name"]}");
            }
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }

    // 4. Показать товар с максимальным количеством
    public void ShowProductWithMaxQuantity()
    {
        if (!CheckConnection()) return;

        string query = @"
            SELECT TOP 1 WITH TIES p.Id, p.Name, c.Name AS CategoryName, m.Name AS ManufactureName,
                   p.Quantity, p.CostPrice, p.Price, p.SupplyDate
            FROM dbo.Product p
            JOIN dbo.Category c ON p.CategoryId = c.Id
            JOIN dbo.Manufacture m ON p.ManufactureId = m.Id
            ORDER BY p.Quantity DESC;";

        try
        {
            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            WriteLine("\n--- PRODUCT WITH MAX QUANTITY ---");
            while (reader.Read())
            {
                WriteLine($"ID: {reader["Id"]} | {reader["Name"]} | Qty: {reader["Quantity"]} | " +
                          $"Type: {reader["CategoryName"]} | Supplier: {reader["ManufactureName"]} | " +
                          $"Cost: {reader["CostPrice"]} | Price: {reader["Price"]}");
            }
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }

    // 5. Показать товар с минимальной себестоимостью
    public void ShowProductWithMinCostPrice()
    {
        if (!CheckConnection()) return;

        string query = @"
            SELECT TOP 1 WITH TIES p.Id, p.Name, c.Name AS CategoryName, m.Name AS ManufactureName,
                   p.Quantity, p.CostPrice, p.Price, p.SupplyDate
            FROM dbo.Product p
            JOIN dbo.Category c ON p.CategoryId = c.Id
            JOIN dbo.Manufacture m ON p.ManufactureId = m.Id
            ORDER BY p.CostPrice ASC;";

        try
        {
            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            WriteLine("\n--- PRODUCT WITH MIN COST PRICE ---");
            while (reader.Read())
            {
                WriteLine($"ID: {reader["Id"]} | {reader["Name"]} | Cost: {reader["CostPrice"]} | " +
                          $"Price: {reader["Price"]} | Qty: {reader["Quantity"]} | " +
                          $"Type: {reader["CategoryName"]} | Supplier: {reader["ManufactureName"]}");
            }
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }
}
