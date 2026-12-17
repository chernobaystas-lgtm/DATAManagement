namespace Homework;

using Microsoft.Data.SqlClient;
using static System.Console;
using System.Data;
using System.Runtime.CompilerServices;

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
            Write("\n Choose your option:");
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
                case 0:
                    sqlProgram.Disconnect();
                    return;
                default:
                    WriteLine("Такого пункта нет в меню.");
                    break;
            }
        }


    }


    static void PrintMenu()
    {
        WriteLine("1.Open Server");
        WriteLine("2.Close Server");
        WriteLine("0. Exit");
    }
}


class SqlProgram
{
    SqlConnection? conn = null;
    SqlDataReader? rdr = null;

    public SqlProgram()
    {
        conn = new SqlConnection();

        string ConStr = @"Server=localhost,1433; Database=Warehouse; User ID=sa; Password=YourStrongPassword123!; TrustServerCertificate=True;";

        conn.ConnectionString = ConStr;
    }


    public void Connect()
    {
        if (conn?.State == ConnectionState.Open)
        {
            WriteLine("You already there (On Server)");
            WriteLine($"Connected to database: {conn.Database}");
            WriteLine($"Server: {conn.DataSource}, Version: {conn.ServerVersion}");
            WriteLine($"State: {conn.State}");

            return;
        }

        try
        {
            conn?.Open();
            if (conn?.State == ConnectionState.Open) { WriteLine("You already there(On Server by Open)"); }
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }

    public void Disconnect()
    {
        if (conn?.State != ConnectionState.Open)
        {
            WriteLine("You already not there (On Server)");
            return;
        }

        try
        {
            conn?.Close();
            if (conn?.State != ConnectionState.Open) { WriteLine("You already not there(On Server by Close)"); }
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }




}

