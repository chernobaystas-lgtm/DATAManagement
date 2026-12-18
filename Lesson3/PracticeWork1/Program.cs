namespace Practice;

using CodeFirst_EF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using static System.Console;
using System.Data;

class Program
{

    static void Main(string[] args)
    {
        OutputEncoding = System.Text.Encoding.UTF8;

        using (SampleContext context = new SampleContext())
        {
            try
            {
                Customer? customer = context.Customer.FirstOrDefault(x => x.Name == "Bob");

                if (customer == null)
                {
                    customer = new Customer
                    {
                        Name = "Bob",
                        dateBD = new DateTime(2007, 1, 1)
                    };

                    context.Customer.Add(customer);
                }

                // Зберегти зміни в БД
                context.SaveChanges();

                Order order1 = new Order();
                order1.ProductName = "prod1";
                order1.PurchaseDate = DateTime.Now;

                Order order2 = new Order();
                order2.ProductName = "prod3";
                order2.PurchaseDate = new DateTime(2024, 01, 01);

                customer.Orders = new List<Order>();

                // Додати дані, використовуючи навігаційні властивості
                customer.Orders.Add(order1);
                customer.Orders.Add(order2);



//customer.Orders = new List<Order>();

//Додати дані, використовуючи навігаційні властивості
/*if (context.Orders.FirstOrDefault(x => x.ProductName == order1.ProductName) == null)*/
customer.Orders.AddRange(order1,order2);

// customer.Orders.Add(order1);
/*if (context.Orders.FirstOrDefault(x => x.ProductName == order2.ProductName) == null)*/
//customer.Orders.Add(order2);



                context.SaveChanges();
                ReadKey();

                // Відкладене завантаження (lazy load / проекция)
                WriteLine("Відкладене завантаження (lazy load)");
                var cust = context.Order
                    .Where(x => x.ProductName == "prod1")
                    .Select(x => x.Customer!.Name)
                    .Distinct();

                foreach (var it in cust)
                    WriteLine(it);

                // Невідкладне завантаження (eager loading)
                WriteLine("\nНевідкладне завантаження (eager loading)");
                var orders = context.Order.Include(o => o.Customer).ToList();
                foreach (var it in orders)
                    WriteLine(it.ProductName + " " + it.Customer?.Name);

                // Явне завантаження (explicit loading)
                WriteLine("\nЯвне завантаження (explicit loading)");
                var order = (from ord in context.Order select ord).FirstOrDefault();
                if (order != null)
                {
                    context.Entry(order).Reference(c => c.Customer).Load();
                    WriteLine("ProductName: " + order.ProductName + " Customer.Name: " + order.Customer?.Name);
                    WriteLine(order.CustomerId);
                }

                var firstCustomer = context.Customer.FirstOrDefault();
                if (firstCustomer != null)
                {
                    context.Entry(firstCustomer).Collection(c => c.Orders!).Load();
                    WriteLine("for " + firstCustomer.Name + ":");
                    foreach (var it in firstCustomer.Orders!)
                        WriteLine("ProductName: " + it.ProductName);
                }
            }
            catch (Exception ex)
            {
                WriteLine(ex.Message);
            }
        }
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

}

