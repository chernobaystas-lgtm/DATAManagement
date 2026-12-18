// using static System.Console;
// using System.Data;
// //Scaffold-DbContext "Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Library;Integrated Security=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Verbose
// //Microsoft.EntityFrameworkCore
// https://entityframeworkcore.tools
// https://entityframeworkcore.design
// //Microsoft.EntityFrameworkCore.SqlServer
//
// using PracticeWork;
// using PracticeWork.Models;
// OutputEncoding = System.Text.Encoding.UTF8;
//
// /* try
// { */
// using(
//     LibraryContext db = new())
//     {
//
//
//     //Вивести назви книг і автора
//     WriteLine("query1...Вивести назви книг і автора");
//     var query1 = from b in db.Books
//                  join a in db.Authors on b.AuthId equals a.Id
//                  select new { b.Title, a.LastName }
//                                 //into res
//                                 //orderby res.LastName
//                                 //select res
//                                 ;
// /*
// var query1 = db.Books
//     .Join(
//         db.Authors,                 // Друга колекція (таблиця для з'єднання)
//         b => b.AuthId,              // Зовнішній ключ із першої колекції (Books)
//         a => a.Id,                  // Первинний ключ із другої колекції (Authors)
//         (b, a) => new               // Селектор результату (аналог select new)
//         {
//             b.Title,
//             a.LastName
//         }
//     );
// //EF Core
// var query1 = db.Books
//     .Select(b => new
//     {
//         b.Title,
//         b.Author.LastName
//     })
//     .OrderBy(res => res.LastName);
// */
//     foreach (var item in query1)
//     {
//         WriteLine(item);
//     }
//     ReadKey();
//     //Вивести книги з указаним діапазоном ціни
//     WriteLine("\nquery2...Вивести книги з указаним діапазоном ціни");
//     var query2 = from c in db.Books
//                  where c.Price > 200 && c.Price < 500
//                  select new
//                  {
//                      ID = c.Id,
//                      Name = c.Title,
//                      c.Price
//                  };
//     foreach (var item in query2)
//     {
//         WriteLine(item);
//     }
//     ReadKey();
//
//     //Вивести книги з указаним діапазоном ціни - стиль методів
//     WriteLine("\nquery3...Вивести книги з указаним діапазоном ціни - стиль методів");
//     var query3 = db.Books
//                  .Where(s => s.Price > 200 && s.Price < 500)
//                  .Select(s => new { s.Id, s.Title });
//     foreach (var item in query3)
//     {
//         WriteLine(item.Title);
//     }
//     ReadKey();
//     //Вивести книги з максимальною ціною
//     WriteLine("\nquery4...Вивести книги з максимальною ціною");
//     var query4 = from s in db.Books
//                  where s.Price ==
//                  (from c in db.Books
//                   select c.Price).Max()
//                  select new { s.Title, s.Price };
//
//
//     //var query4 = db.Books
//     //                     .Where(x => x.Price == db.Books.Max(c => c.Price))
//     //                     .Select(x => new { x.Title, x.Price });
//     foreach (var item in query4)
//     {
//         WriteLine(item.Title + ' ' + item.Price);
//     }
//     ReadKey();
//     //Выбрати 4 найдорожчі за ціною  книги
//     WriteLine("\nquery5...Выбрати 4 найдорожчі за ціною  книги");
//     var query5 = (from s in db.Books
//                   orderby s.Price descending
//                   select s).Take(4);
//
//     foreach (var item in query5)
//     {
//         WriteLine(item.Title + ' ' + item.Price);
//     }
//     ReadKey();
//
//     //Вивести книги заданого автора
//     WriteLine("\nquery6...Вивести книги заданого автора \nВведіть прізвище автора:");
//     string? authlastname = ReadLine();
//     var query6 = from b in db.Books
//                  where b.AuthId == (from a in db.Authors
//                                     where a.LastName == authlastname
//                                     select a.Id).FirstOrDefault()
//                  select b.Title;
// /*
// db.Books
//     .Where(b => b.AuthId == db.Authors
//         .Where(a => a.LastName == authlastname)
//         .Select(a => a.Id)
//         .FirstOrDefault())
//     .Select(b => b.Title);
// */
//
//
//     foreach (var item in query6)
//     {
//         WriteLine(item);
//     }
//     ReadKey();
//
//
//
//     //Згрупувати книги за автором
//     WriteLine("\nquery7...Згрупувати книги за автором");
//     var query7 =
//             from b in db.Books
//             group b.Title by b.AuthId into gr
//             select new { gr.Key, Gr = gr.ToList() } into glist
//             from a in db.Authors
//             where a.Id == glist.Key  //.Join
//             select new { a.LastName, glist.Gr };
// /*
// db.Books
//     .GroupBy(b => b.AuthId, b => b.Title)   // group b.Title by b.AuthId into gr
//     .Select(gr => new
//     {
//         gr.Key,
//         Gr = gr.ToList()//перед з'єднанням із БД може викликати помилку, оскільки реляційна BD не може повернути вкладену колекцію в одній комірці.
//     })                                      // select new { gr.Key, Gr = gr.ToList() } into glist
//     .Join(
//         db.Authors,
//         glist => glist.Key,
//         a => a.Id,
//         (glist, a) => new
//         {
//             a.LastName,
//             glist.Gr
//         }
//     );
// var query7metod = db.Authors
//     .Where(a => a.Books.Any())
//     .Select(a => new
//     {
//         a.LastName,
//         Gr = a.Books.Select(b => b.Title).ToList()
//     });
// */
//
//     foreach (var item in query7)
//     {
//         WriteLine("\nAuthor: " + item.LastName + "\nBooks:");
//         foreach (var grop in item.Gr) WriteLine(grop);
//     }
//     ReadKey();
//
//
//     //Згрупувати книги за критерієм: ціна <= 500
//     var query8 = from b in db.Books
//                  group b by new
//                  {
//                      Criter = b.Price <= 500
//                  };
//
//
//     WriteLine("\nquery8...Згрупувати книги за критерієм: ціна <= 500");
//     foreach (var item in query8)
//     {
//         WriteLine("Price:  " + (item.Key.Criter ? "<=" : ">") + "500");
//         foreach (var _book in item) WriteLine(_book.Title + " " + _book.Price);
//     }
//     ReadKey();
//
//     WriteLine("\nquery8_1...Згрупувати книги за критерієм: ціна <= 500");
//
//     var query8_1 = db.Books.GroupBy(x => new { Criterion = x.Price <= 500 });
//
//     foreach (var item in query8_1)
//     {
//         WriteLine("Price:  " + (item.Key.Criterion ? "<=" : ">") + "500");
//         foreach (var _book in item) WriteLine(_book.Title + " " + _book.Price);
//     }
//
//     ReadKey();
//
//     //CRUD - запити (Create, Update, Delete)
//     WriteLine("\nCRUD - запити");
//     var book = db.Books.Where(x => x.AuthId == 1).FirstOrDefault();
//     if (book != null) book.Price = 567;
//     db.SaveChanges();
//     WriteLine("\nЦіну змінено.");
//     ReadKey();
//     Author? auth = new() { FirstName = "Олена", LastName = "Бджілка" };
//     if (db.Authors.SingleOrDefault(x => x.LastName == auth.LastName) == null)
//     {
//         db.Authors.Add(auth);
//
//         db.SaveChanges();
//         WriteLine($"Додано автора {auth.LastName} ");
//     }
//
//     if (!db.Authors.Any(x => x.LastName == auth.LastName))
//     {
//         db.Authors.Add(auth);
//         db.SaveChanges();
//         WriteLine($"Додано автора {auth.LastName} ");
//     }
//     ReadKey();
//     auth = db.Authors.Where(x => x.LastName == "Бджілка").FirstOrDefault();
//     if (auth != null) { db.Authors.Remove(auth); WriteLine($"Видалено автора {auth.LastName} "); }
//     else WriteLine("Немає такого автора");
//     db.SaveChanges();}
// /* }
// catch (Exception ex)
// { WriteLine(ex.Message); ReadKey();} */
