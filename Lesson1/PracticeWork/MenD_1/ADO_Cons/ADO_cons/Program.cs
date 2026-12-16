
using Microsoft.Data.SqlClient;
using static System.Console;

OutputEncoding = System.Text.Encoding.UTF8;
SqlProgram pr = new SqlProgram();
//pr.InsertData();
pr.ReadData();






class SqlProgram
{
    SqlConnection? conn = null;
    SqlDataReader? rdr = null;

    public SqlProgram()
    {
        conn = new SqlConnection();

/*         string ConStr = @"Data Source = (localdb)\MSSQLLocalDB; Initial Catalog = Library; Integrated Security = SSPI;";
        //string ConStr = @"Data Source = (localdb)\MSSQLLocalDB; Initial Catalog = Library; User ID = CUser; Password = '1111'; "; */
        string ConStr = @"Data Source = localhost,1433; Initial Catalog = Library; User ID = Mark; Password = StrongP@ss2026!; TrustServerCertificate = True;";
        conn.ConnectionString = ConStr;


    }


    public void InsertData()
    {
        try
        {
            //string TextCom = @"insert into Authors (FirstName,LastName)  values ('Marko','Vovchok')";
            WriteLine("Введіть ім'я:");
            string? FN = ReadLine();
            WriteLine("Введіть прізвище:");
            string? LN = ReadLine();
            string TextCom = "insert into Authors (FirstName,LastName)  values (N'" + FN + "',N'" + LN + "')";
            // string TextCom = @"insert into Books (AuthID,Title,Price)  values (1,N'I , robot',300)";

            SqlCommand cmd = new SqlCommand(TextCom, conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message + "  Ok");
            if (conn != null) conn.Close();
        }
    }
    public void ReadData()
    {
        try
        {

            /* string TextCom = @"select * from  Books;select * from  Authors"; */
            //string TextCom = @"select  * from  Books where Books.AuthID = 1";
            //string TextCom = @"select Title from  Books, Authors where Books.AuthID = Authors.Id AND Authors.LastName = N'Гоголь'";
            //string TextCom = @"select count(*) from  Books";
            string TextCom = @"select Title from  Books, Authors where Books.AuthID = Authors.Id AND Authors.LastName = @p1";

            SqlCommand cmd = new SqlCommand(TextCom, conn);
            //cmd.Parameters.AddWithValue("@p1", "Азимов");


            ////----------------------------
            //SqlParameter sqlparam = new SqlParameter();
            //sqlparam.SqlDbType = System.Data.SqlDbType.Float;
            //sqlparam.ParameterName = "@p2";
            //sqlparam.Value = 300;
            //SqlCommand cmd = new SqlCommand();
            //cmd.Parameters.Add(sqlparam);
            //cmd.Parameters.AddWithValue("@p1", "Азимов");
            //string TextCom1 = @"select Title from  Books, Authors where Books.AuthID = Authors.Id AND Authors.LastName = @p1 AND Books.Price>@p2";
            //cmd.Connection = conn;
            //cmd.CommandText = TextCom1;
            ////----------------------------------
            conn.Open();
            rdr = cmd.ExecuteReader();
            do
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    SetCursorPosition(i * 25, CursorTop);
                    Write(rdr.GetName(i) + "\t");
                }
                WriteLine();
                while (rdr.Read())
                {
                    for (int i = 0; i < rdr.FieldCount; i++)
                    {
                        SetCursorPosition(i * 25, CursorTop);
                        Write(rdr[i].ToString() + "\t");
                    }
                    WriteLine();
                }
            }
            while (rdr.NextResult());

        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
        finally
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
        }

    }


}



/*

   Для переносу БД на другий сервер потрібно
    1.  скопіювати файли *.mdf *.ldf
    2.  приєднати БД за допомогою скрипта
        CREATE DATABASE MyDatabase ON
        (FILENAME = 'c:\StudentsDB.mdf'),
        (FILENAME = ' c:\StudentsDB.ldf')
        FOR ATTACH;

*/




/* тригер для перевірки вводу вже існуючих даних  Варіант 1
GO
CREATE TRIGGER [OnInsEqual]
ON Authors
INSTEAD OF INSERT
AS
BEGIN
	SET NOCOUNT ON
	IF EXISTS (SELECT * FROM Authors where  Authors.LastName = (SELECT LastName from INSERTED))
	BEGIN
    ROLLBACK TRAN
	RAISERROR ('Вже існує.',16,10)
	END

    ELSE
    INSERT INTO Authors (FirstName, LastName) (SELECT FirstName, LastName FROM INSERTED)
END   */

/* тригер для перевірки вводу вже існуючих даних  Варіант 2
GO
CREATE TRIGGER [OnInsEqual]
ON Authors
INSTEAD OF INSERT
AS
BEGIN
	SET NOCOUNT ON
	IF EXISTS (SELECT * FROM Authors where  Authors.LastName = (SELECT LastName from INSERTED))
    THROW 50000,'Already exists',1

    ELSE
    INSERT INTO Authors (FirstName, LastName) (SELECT FirstName, LastName FROM INSERTED)
END   */

/* тригер для перевірки вводу вже існуючих даних  Варіант  3
GO
CREATE TRIGGER [OnInsEqual]
ON Authors
INSTEAD OF INSERT
AS
BEGIN
	DECLARE @VAR INT
	SET @VAR=0
	SET NOCOUNT ON
	SELECT @VAR= COUNT(Id) FROM Authors where  Authors.LastName = (SELECT LastName FROM INSERTED)
	IF @VAR > 0
		THROW 50000,'Already exists',1
	ELSE
    INSERT INTO Authors VALUES((SELECT FirstName FROM INSERTED), (SELECT LastName FROM INSERTED))
END  */