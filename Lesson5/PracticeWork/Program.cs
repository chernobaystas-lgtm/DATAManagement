using System;
using System.Collections.Generic;
using My_Rozetka.Models;
using static System.Console;

namespace My_Rozetka;

class Program
{
    static void Main(string[] args)
    {
        OutputEncoding = System.Text.Encoding.UTF8;

        using MobileContext db = new();

        // 1. Поставщики (Supplier)
        var supTech = new Supplier
        {
            Name = "Олег",
            LastName = "Савченко",
            Login = "tech_opt",
            SupplierCompany = "ERC Distribution",
            Office = "Київ, вул. Марка Вовчка, 18А"
        };

        var supBooks = new Supplier
        {
            Name = "Марина",
            LastName = "Лисенко",
            Login = "book_opt",
            SupplierCompany = "Книжковий Клуб",
            Office = "Харків, просп. Гагаріна, 20"
        };

        db.Suppliers.AddRange(supTech, supBooks);

        // 2. Книги (Book)
        db.Books.AddRange(
            new Book
            {
                Name = "CLR via C#",
                Company = "Microsoft Press",
                Price = 1850,
                Author = "Jeffrey Richter",
                Pages = 896,
                Genre = BookGenre.Programming,
                Cover = CoverType.Hardcover,
                Supplier = supBooks
            },
            new Book
            {
                Name = "Відьмак. Останнє бажання",
                Company = "КСД",
                Price = 420,
                Author = "Анджей Сапковський",
                Pages = 320,
                Genre = BookGenre.Fantasy,
                Supplier = supBooks
            }
        );

        // 3. Одежда (Clothing)
        db.Clothings.AddRange(
            new Clothing
            {
                Name = "Худі Oversize",
                Company = "Staff",
                Price = 1350,
                Size = ClothingSize.L,
                Gender = GenderCategory.Men,
                Season = SeasonType.DemiSeason,
                Color = "Black"
            },
            new Clothing
            {
                Name = "Куртка зимова",
                Company = "The North Face",
                Price = 8900,
                Size = ClothingSize.M,
                Gender = GenderCategory.Unisex,
                Season = SeasonType.Winter,
                Color = "Navy"
            }
        );

        // 4. Техника (Technique)
        db.Techniques.AddRange(
            new Technique
            {
                Name = "Ноутбук ASUS ROG Strix",
                Company = "ASUS",
                Price = 54999,
                WarrantyMonths = 24,
                PowerWatts = 240,
                EnergyEfficiency = EnergyClass.APlus,
                Color = "Dark Gray",
                IsSmart = true,
                Supplier = supTech
            },
            new Technique
            {
                Name = "Кавомашина DeLonghi Magnifica",
                Company = "DeLonghi",
                Price = 16499,
                WarrantyMonths = 12,
                PowerWatts = 1450,
                EnergyEfficiency = EnergyClass.A,
                Color = "Silver",
                IsSmart = false,
                Supplier = supTech
            }
        );

        // 5. Покупатели (Customer)
        db.Customers.AddRange(
            new Customer
            {
                Name = "Максим",
                LastName = "Шевченко",
                Login = "max_vip",
                Email = "max@gmail.com",
                PhoneNumber = "+380501234567",
                Vip = true,
                Loyalty = LoyaltyLevel.Gold,
                BonusPoints = 1500
            },
            new Customer
            {
                Name = "Анна",
                LastName = "Коваль",
                Login = "anna_k",
                Email = "anna@gmail.com",
                PhoneNumber = "+380679876543",
                Vip = false,
                Loyalty = LoyaltyLevel.Regular,
                BonusPoints = 120
            }
        );

        // 6. Сотрудники (Employee)
        db.Employees.AddRange(
            new Employee
            {
                Name = "Дмитро",
                LastName = "Бондар",
                Login = "admin_dima",
                Position = EmployeeRole.Administrator,
                Salary = 32000m,
                Department = "Адміністрація"
            },
            new Employee
            {
                Name = "Ірина",
                LastName = "Мельник",
                Login = "sales_ira",
                Position = EmployeeRole.SalesConsultant,
                Salary = 21000m,
                Department = "Торговий зал"
            }
        );

        db.SaveChanges();

        // ==================== ВЫВОД ИЗ БД ====================

        WriteLine("\n=== УСІ ТОВАРИ (Поліморфний запит до Products) ===");
        foreach (var p in db.Products)
            WriteLine(p);

        WriteLine("\n=== ПОКУПЦІ ===");
        foreach (var c in db.Customers)
            WriteLine(c);

        WriteLine("\n=== ПОСТАЧАЛЬНИКИ ===");
        foreach (var s in db.Suppliers)
            WriteLine($"{s.Id}. {s.SupplierCompany} | Контакт: {s.Name} {s.LastName} | Офіс: {s.Office}");

        WriteLine("\n=== ПРАЦІВНИКИ ===");
        foreach (var e in db.Employees)
            WriteLine(e);
    }

    static void PrintAllProducts()
    {
        using (MobileContext db = new MobileContext())
        {
            var products = db.Products.ToList();

            foreach (var product in products)
            {
                WriteLine($"{product.Name} | {product.Company} | {product.Price} грн");

                if (product is Book book)
                {
                    WriteLine($"  [Книга] Автор: {book.Author}, Страниц: {book.Pages}, Жанр: {book.Genre}");
                }
                else if (product is Clothing cloth)
                {
                    WriteLine($"  [Одежда] Размер: {cloth.Size}, Цвет: {cloth.Color}, Сезон: {cloth.Season}");
                }
                else if (product is Technique tech)
                {
                    WriteLine($"  [Техника] Гарантия: {tech.WarrantyMonths} мес., Мощность: {tech.PowerWatts}W, Smart: {tech.IsSmart}");
                }
            }
        }
    }

    static void AddBook()
    {
        using (MobileContext db = new MobileContext())
        {
            Write("Название книги: ");
            string name = ReadLine() ?? "";

            Write("Издательство (Company): ");
            string company = ReadLine() ?? "";

            Write("Цена: ");
            if (!int.TryParse(ReadLine(), out int price) || price < 0)
            {
                WriteLine("Некорректная цена!");
                return;
            }

            Write("Автор: ");
            string author = ReadLine() ?? "";

            Write("Количество страниц: ");
            int.TryParse(ReadLine(), out int pages);

            db.Books.Add(new Book
            {
                Name = name,
                Company = company,
                Price = price,
                Author = author,
                Pages = pages
            });

            db.SaveChanges();
            WriteLine("Книга добавлена!");
        }
    }

    static void AddClothing()
    {
        using (MobileContext db = new MobileContext())
        {
            Write("Название одежды: ");
            string name = ReadLine() ?? "";

            Write("Бренд (Company): ");
            string company = ReadLine() ?? "";

            Write("Цена: ");
            if (!int.TryParse(ReadLine(), out int price) || price < 0)
            {
                WriteLine("Некорректная цена!");
                return;
            }

            Write("Цвет: ");
            string color = ReadLine() ?? "Black";

            Write("Размер (1-XS, 2-S, 3-M, 4-L, 5-XL, 6-XXL): ");
            ClothingSize size = Enum.TryParse(ReadLine(), out ClothingSize s) ? s : ClothingSize.M;

            db.Clothings.Add(new Clothing
            {
                Name = name,
                Company = company,
                Price = price,
                Color = color,
                Size = size
            });

            db.SaveChanges();
            WriteLine("Одежда добавлена!");
        }
    }

    static void AddTechnique()
    {
        using (MobileContext db = new MobileContext())
        {
            Write("Название техники: ");
            string name = ReadLine() ?? "";

            Write("Бренд (Company): ");
            string company = ReadLine() ?? "";

            Write("Цена: ");
            if (!int.TryParse(ReadLine(), out int price) || price < 0)
            {
                WriteLine("Некорректная цена!");
                return;
            }

            Write("Гарантия (мес.): ");
            int.TryParse(ReadLine(), out int warranty);

            Write("Мощность (Вт): ");
            int.TryParse(ReadLine(), out int power);

            db.Techniques.Add(new Technique
            {
                Name = name,
                Company = company,
                Price = price,
                WarrantyMonths = warranty,
                PowerWatts = power
            });

            db.SaveChanges();
            WriteLine("Техника добавлена!");
        }
    }

    static void UpdateProduct()
    {
        using (MobileContext db = new MobileContext())
        {
            Write("Введите название товара: ");
            string name = ReadLine() ?? "";

            var product = db.Products.FirstOrDefault(p => p.Name == name);

            if (product == null)
            {
                WriteLine("Товар не найден!");
                return;
            }

            Write("Новое название (Enter чтобы пропустить): ");
            string newName = ReadLine() ?? "";

            Write("Новый бренд/компания: ");
            string newCompany = ReadLine() ?? "";

            Write("Новая цена: ");
            string priceInput = ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(newName))
                product.Name = newName;

            if (!string.IsNullOrWhiteSpace(newCompany))
                product.Company = newCompany;

            if (!string.IsNullOrWhiteSpace(priceInput))
            {
                if (int.TryParse(priceInput, out int newPrice) && newPrice >= 0)
                    product.Price = newPrice;
                else
                    WriteLine("Некорректная цена!");
            }

            if (product is Book book)
            {
                Write("Новый автор: ");
                string newAuthor = ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(newAuthor))
                    book.Author = newAuthor;
            }
            else if (product is Clothing cloth)
            {
                Write("Новый цвет: ");
                string newColor = ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(newColor))
                    cloth.Color = newColor;
            }
            else if (product is Technique tech)
            {
                Write("Новая гарантия (мес.): ");
                string newWarranty = ReadLine() ?? "";
                if (int.TryParse(newWarranty, out int w) && w >= 0)
                    tech.WarrantyMonths = w;
            }

            db.SaveChanges();
            WriteLine("Данные товара обновлены!");
        }
    }

    static void DeleteProduct()
    {
        using (MobileContext db = new MobileContext())
        {
            Write("Введите название товара: ");
            string name = ReadLine() ?? "";

            var product = db.Products.FirstOrDefault(p => p.Name == name);

            if (product == null)
            {
                WriteLine("Товар не найден!");
                return;
            }

            WriteLine($"Удалить {product.Name}? (y/n)");
            string answer = ReadLine() ?? "";

            if (answer.ToLower() != "y")
            {
                WriteLine("Удаление отменено.");
                return;
            }

            db.Products.Remove(product);
            db.SaveChanges();

            WriteLine("Товар удалён!");
        }
    }


}
