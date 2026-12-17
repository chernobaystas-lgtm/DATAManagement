IF DB_ID(N'Warehouse') IS NULL
BEGIN
    CREATE DATABASE Warehouse;
END;
GO


USE Warehouse;
GO


DROP TABLE IF EXISTS dbo.Product;
DROP TABLE IF EXISTS dbo.Category;
DROP TABLE IF EXISTS dbo.Manufacture;
GO




CREATE TABLE Category
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,

);
GO

CREATE TAblE Manufacture(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
);
GO




CREATE TABLE Product
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    CategoryId INT NOT NULL FOREIGN KEY REFERENCES Category(Id),
    ManufactureId INT NOT NULL FOREIGN KEY REFERENCES Manufacture(Id),
    Quantity INT NOT NULL,
    CostPrice INT Not null,
    Price INT Not Null,
    SupplyDate DATE NOT NULL DEFAULT GETDATE()
);
GO

USE Warehouse;
GO

-- 1. Категории (Id: 1 - Электроника, 2 - Периферия, 3 - Комплектующие, 4 - Сетевое оборудование)
INSERT INTO Category (Name)
VALUES
    (N'Ноутбуки и ПК'),
    (N'Периферия'),
    (N'Комплектующие'),
    (N'Сетевое оборудование');
GO

-- 2. Производители (Id: 1 - ASUS, 2 - Logitech, 3 - Samsung, 4 - TP-Link, 5 - Kingston)
INSERT INTO Manufacture (Name)
VALUES
    (N'ASUS'),
    (N'Logitech'),
    (N'Samsung'),
    (N'TP-Link'),
    (N'Kingston');
GO

-- 3. Товары на складе (CostPrice < Price, разные даты поставок и количество)
INSERT INTO Product (Name, CategoryId, ManufactureId, Quantity, CostPrice, Price, SupplyDate)
VALUES
    (N'Ноутбук ASUS VivoBook 15', 1, 1, 12, 480, 620, '2026-11-10'),
    (N'Игровой ноутбук ASUS TUF Gaming', 1, 1, 5, 850, 1050, '2026-12-01'),
    (N'Беспроводная мышь Logitech MX Master 3S', 2, 2, 25, 70, 99, '2026-11-15'),
    (N'Механическая клавиатура Logitech G Pro', 2, 2, 14, 95, 130, '2026-11-20'),
    (N'Монитор Samsung Odyssey G5 27"', 2, 3, 8, 210, 275, '2026-12-05'),
    (N'SSD накопитель Samsung 980 PRO 1TB', 3, 3, 30, 65, 90, '2026-10-28'),
    (N'Оперативная память Kingston Fury 16GB DDR5', 3, 5, 40, 45, 65, '2026-11-18'),
    (N'Wi-Fi роутер TP-Link Archer AX55', 4, 4, 18, 55, 78, '2026-12-10'),
    (N'Коммутатор TP-Link TL-SG108 8-Port', 4, 4, 22, 20, 32, '2026-12-12'),
    (N'Внешний SSD Kingston XS2000 500GB', 3, 5, 15, 50, 72, '2026-12-15');
GO
