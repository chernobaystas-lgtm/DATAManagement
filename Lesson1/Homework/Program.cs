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
                case 8:
                    sqlProgram.ShowProductsByCategory();
                    break;
                case 9:
                    sqlProgram.ShowProductsByManufacturer();
                    break;
                case 10:
                    sqlProgram.ShowOldestProduct();
                    break;
                case 11:
                    sqlProgram.ShowAverageQuantityByCategory();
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
        WriteLine("8. Show products by category");
        WriteLine("9. Show products by supplier");
        WriteLine("10. Show oldest product in warehouse");
        WriteLine("11. Show average quantity by product type");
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

    // Задание 4.1: Показать товары заданной категории
    public void ShowProductsByCategory()
    {
        if (!CheckConnection()) return;

        ShowAllCategories();
        Write("\nEnter Category ID: ");
        if (!int.TryParse(ReadLine(), out int categoryId))
        {
            WriteLine("Invalid ID.");
            return;
        }

        string query = @"
            SELECT p.Id, p.Name, c.Name AS CategoryName, m.Name AS ManufactureName,
                   p.Quantity, p.CostPrice, p.Price, p.SupplyDate
            FROM dbo.Product p
            JOIN dbo.Category c ON p.CategoryId = c.Id
            JOIN dbo.Manufacture m ON p.ManufactureId = m.Id
            WHERE p.CategoryId = @CategoryId;";

        try
        {
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CategoryId", categoryId);
            using SqlDataReader reader = cmd.ExecuteReader();

            WriteLine("\n--- PRODUCTS IN SELECTED CATEGORY ---");
            bool found = false;
            while (reader.Read())
            {
                found = true;
                WriteLine($"ID: {reader["Id"]} | {reader["Name"]} | Supplier: {reader["ManufactureName"]} | " +
                $"Qty: {reader["Quantity"]} | Cost: {reader["CostPrice"]} | Price: {reader["Price"]}");
            }
            if (!found) WriteLine("No products found in this category.");
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }
    // Задание 4.2: Показать товары заданного поставщика
    public void ShowProductsByManufacturer()
    {
        if (!CheckConnection()) return;
        ShowAllManufacturers();
        Write("\nEnter Supplier ID: ");
        if (!int.TryParse(ReadLine(), out int manufactureId))
        {
            WriteLine("Invalid ID.");
            return;
        }
        string query = @"
SELECT p.Id, p.Name, c.Name AS CategoryName, m.Name AS ManufactureName,
p.Quantity, p.CostPrice, p.Price, p.SupplyDate
FROM dbo.Product p
JOIN dbo.Category c ON p.CategoryId = c.Id
JOIN dbo.Manufacture m ON p.ManufactureId = m.Id
WHERE p.ManufactureId = @ManufactureId;";
        try
        {
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ManufactureId", manufactureId);
            using SqlDataReader reader = cmd.ExecuteReader();
            WriteLine("\n--- PRODUCTS BY SELECTED SUPPLIER ---");
            bool found = false;
            while (reader.Read())
            {
                found = true;
                WriteLine($"ID: {reader["Id"]} | {reader["Name"]} | Type: {reader["CategoryName"]} | " +
                $"Qty: {reader["Quantity"]} | Cost: {reader["CostPrice"]} | Price: {reader["Price"]}");
            }
            if (!found) WriteLine("No products found for this supplier.");
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }
    // Задание 4.3: Показать товар, который находится на складе дольше всех
    public void ShowOldestProduct()
    {
        if (!CheckConnection()) return;
        string query = @"
SELECT TOP 1 WITH TIES p.Id, p.Name, c.Name AS CategoryName, m.Name AS ManufactureName,
p.Quantity, p.CostPrice, p.Price, p.SupplyDate
FROM dbo.Product p
JOIN dbo.Category c ON p.CategoryId = c.Id
JOIN dbo.Manufacture m ON p.ManufactureId = m.Id
ORDER BY p.SupplyDate ASC;";
        try
        {
            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            WriteLine("\n--- OLDEST PRODUCT IN WAREHOUSE ---");
            while (reader.Read())
            {
                WriteLine($"ID: {reader["Id"]} | {reader["Name"]} | Supply Date: {((DateTime)reader["SupplyDate"]):yyyy-MM-dd} | " +
                $"Type: {reader["CategoryName"]} | Supplier: {reader["ManufactureName"]} | Qty: {reader["Quantity"]}");
            }
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }
    // Задание 4.4: Показать среднее количество товаров по каждому типу товара
    public void ShowAverageQuantityByCategory()
    {
        if (!CheckConnection()) return;
        string query = @"
SELECT c.Name AS CategoryName, AVG(CAST(p.Quantity AS FLOAT)) AS AvgQuantity
FROM dbo.Category c
LEFT JOIN dbo.Product p ON c.Id = p.CategoryId
GROUP BY c.Id, c.Name;";
        try
        {
            using SqlCommand cmd = new SqlCommand(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();
            WriteLine("\n--- AVERAGE QUANTITY BY PRODUCT TYPE ---");
            while (reader.Read())
            {
                string avg = reader["AvgQuantity"] == DBNull.Value
                ? "0"
                : $"{Convert.ToDouble(reader["AvgQuantity"]):F2}";
                WriteLine($"Type: {reader["CategoryName"]} | Average Qty: {avg}");
            }
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }
}