USE master;
GO
IF DB_ID(N'Obuv_M3') IS NULL EXEC(N'CREATE DATABASE Obuv_M3');
GO
USE Obuv_M3;
GO
SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRANSACTION;

CREATE TABLE dbo.UserRole (
    UserRoleID int NOT NULL,
    Name nvarchar(100) NOT NULL UNIQUE,
    PRIMARY KEY (UserRoleID)
);
INSERT INTO dbo.UserRole (UserRoleID, Name) VALUES
(1, N'Администратор'),
(2, N'Менеджер'),
(3, N'Авторизированный клиент');

CREATE TABLE dbo.AppUser (
    AppUserID int NOT NULL,
    UserRoleID int NOT NULL REFERENCES dbo.UserRole(UserRoleID),
    FullName nvarchar(160) NOT NULL,
    LoginName nvarchar(160) NOT NULL UNIQUE,
    UserPassword nvarchar(128) NOT NULL,
    PRIMARY KEY (AppUserID)
);
INSERT INTO dbo.AppUser (AppUserID, UserRoleID, FullName, LoginName, UserPassword) VALUES
(1, 1, N'Никифорова Весения Николаевна', N'94d5ous@gmail.com', N'uzWC67'),
(2, 1, N'Сазонов Руслан Германович', N'uth4iz@mail.com', N'2L6KZG'),
(3, 1, N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ'),
(4, 2, N'Степанов Михаил Артёмович', N'1diph5e@tutanota.com', N'8ntwUp'),
(5, 2, N'Ворсин Петр Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR'),
(6, 2, N'Старикова Елена Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv'),
(7, 3, N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9'),
(8, 3, N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
(9, 3, N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT'),
(10, 3, N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr');

CREATE TABLE dbo.ProductType (
    ProductTypeID int NOT NULL,
    Name nvarchar(100) NOT NULL UNIQUE,
    PRIMARY KEY (ProductTypeID)
);
INSERT INTO dbo.ProductType (ProductTypeID, Name) VALUES
(1, N'Ботинки'),
(2, N'Туфли'),
(3, N'Кроссовки'),
(4, N'Полуботинки'),
(5, N'Кеды'),
(6, N'Тапочки'),
(7, N'Сапоги');

CREATE TABLE dbo.Unit (
    UnitID int NOT NULL,
    Name nvarchar(100) NOT NULL UNIQUE,
    PRIMARY KEY (UnitID)
);
INSERT INTO dbo.Unit (UnitID, Name) VALUES
(1, N'шт.');

CREATE TABLE dbo.Supplier (
    SupplierID int NOT NULL,
    Name nvarchar(100) NOT NULL UNIQUE,
    PRIMARY KEY (SupplierID)
);
INSERT INTO dbo.Supplier (SupplierID, Name) VALUES
(1, N'Kari'),
(2, N'Обувь для вас');

CREATE TABLE dbo.Manufacturer (
    ManufacturerID int NOT NULL,
    Name nvarchar(100) NOT NULL UNIQUE,
    PRIMARY KEY (ManufacturerID)
);
INSERT INTO dbo.Manufacturer (ManufacturerID, Name) VALUES
(1, N'Kari'),
(2, N'Marco Tozzi'),
(3, N'Рос'),
(4, N'Rieker'),
(5, N'Alessio Nesca'),
(6, N'CROSBY');

CREATE TABLE dbo.Category (
    CategoryID int NOT NULL,
    Name nvarchar(100) NOT NULL UNIQUE,
    PRIMARY KEY (CategoryID)
);
INSERT INTO dbo.Category (CategoryID, Name) VALUES
(1, N'Женская обувь'),
(2, N'Мужская обувь');

CREATE TABLE dbo.Product (
    Article nvarchar(20) NOT NULL,
    ProductTypeID int NOT NULL REFERENCES dbo.ProductType(ProductTypeID),
    UnitID int NOT NULL REFERENCES dbo.Unit(UnitID),
    SupplierID int NOT NULL REFERENCES dbo.Supplier(SupplierID),
    ManufacturerID int NOT NULL REFERENCES dbo.Manufacturer(ManufacturerID),
    CategoryID int NOT NULL REFERENCES dbo.Category(CategoryID),
    Price decimal(12,2) NOT NULL CHECK(Price>=0),
    Discount tinyint NOT NULL CHECK(Discount<=100),
    MinSize tinyint NOT NULL,
    MaxSize tinyint NOT NULL,
    Description nvarchar(1000) NOT NULL,
    Photo nvarchar(255) NULL,
    CHECK(MinSize<=MaxSize),
    PRIMARY KEY (Article)
);
INSERT INTO dbo.Product (Article, ProductTypeID, UnitID, SupplierID, ManufacturerID, CategoryID, Price, Discount, MinSize, MaxSize, Description, Photo) VALUES
(N'А112Т4', 1, 1, 1, 1, 1, 4990, 3, 36, 41, N'Женские Ботинки демисезонные kari', N'1.jpg'),
(N'F635R4', 1, 1, 2, 2, 1, 3244, 2, 36, 41, N'Ботинки Marco Tozzi женские демисезонные, размер 39, цвет бежевый', N'2.jpg'),
(N'H782T5', 2, 1, 1, 1, 2, 4499, 4, 40, 45, N'Туфли kari мужские классика MYZ21AW-450A, размер 43, цвет: черный', N'3.jpg'),
(N'G783F5', 1, 1, 1, 3, 2, 5900, 2, 40, 45, N'Мужские ботинки Рос-Обувь кожаные с натуральным мехом', N'4.jpg'),
(N'J384T6', 1, 1, 2, 4, 2, 3800, 2, 40, 45, N'B3430/14 Полуботинки мужские Rieker', N'5.jpg'),
(N'D572U8', 3, 1, 2, 3, 2, 4100, 3, 40, 45, N'129615-4 Кроссовки мужские', N'6.jpg'),
(N'F572H7', 2, 1, 1, 2, 1, 2700, 2, 36, 41, N'Туфли Marco Tozzi женские летние, размер 39, цвет черный', N'7.jpg'),
(N'D329H3', 4, 1, 2, 5, 1, 1890, 4, 36, 41, N'Полуботинки Alessio Nesca женские 3-30797-47, размер 37, цвет: бордовый', N'8.jpg'),
(N'B320R5', 2, 1, 1, 4, 1, 4300, 2, 36, 41, N'Туфли Rieker женские демисезонные, размер 41, цвет коричневый', N'9.jpg'),
(N'G432E4', 2, 1, 1, 1, 1, 2800, 3, 36, 41, N'Туфли kari женские TR-YR-413017, размер 37, цвет: черный', N'10.jpg'),
(N'S213E3', 4, 1, 2, 6, 2, 2156, 3, 40, 45, N'407700/01-01 Полуботинки мужские CROSBY', NULL),
(N'E482R4', 4, 1, 1, 1, 1, 1800, 2, 36, 41, N'Полуботинки kari женские MYZ20S-149, размер 41, цвет: черный', NULL),
(N'S634B5', 5, 1, 2, 6, 2, 5500, 3, 40, 45, N'Кеды Caprice мужские демисезонные, размер 42, цвет черный', NULL),
(N'K345R4', 4, 1, 2, 6, 2, 2100, 2, 40, 45, N'407700/01-02 Полуботинки мужские CROSBY', NULL),
(N'O754F4', 2, 1, 2, 4, 1, 5400, 4, 36, 41, N'Туфли женские демисезонные Rieker артикул 55073-68/37', NULL),
(N'G531F4', 1, 1, 1, 1, 1, 6600, 12, 36, 41, N'Ботинки женские зимние ROMER арт. 893167-01 Черный', NULL),
(N'J542F5', 6, 1, 1, 1, 2, 500, 13, 40, 45, N'Тапочки мужские Арт.70701-55-67син р.41', NULL),
(N'B431R5', 1, 1, 2, 4, 2, 2700, 2, 40, 45, N'Мужские кожаные ботинки/мужские ботинки', NULL),
(N'P764G4', 2, 1, 1, 6, 1, 6800, 15, 36, 41, N'Туфли женские, ARGO, размер 38', NULL),
(N'C436G5', 1, 1, 1, 5, 1, 10200, 15, 36, 41, N'Ботинки женские, ARGO, размер 40', NULL),
(N'F427R5', 1, 1, 2, 4, 1, 11800, 15, 36, 41, N'Ботинки на молнии с декоративной пряжкой FRAU', NULL),
(N'N457T5', 4, 1, 1, 6, 1, 4600, 3, 36, 41, N'Полуботинки Ботинки черные зимние, мех', NULL),
(N'D364R4', 2, 1, 1, 1, 1, 12400, 16, 36, 41, N'Туфли Luiza Belly женские Kate-lazo черные из натуральной замши', NULL),
(N'S326R5', 6, 1, 2, 6, 2, 9900, 17, 40, 45, N'Мужские кожаные тапочки "Профиль С.Дали"', NULL),
(N'L754R4', 4, 1, 1, 1, 1, 1700, 2, 36, 41, N'Полуботинки kari женские WB2020SS-26, размер 38, цвет: черный', NULL),
(N'M542T5', 3, 1, 2, 4, 2, 2800, 18, 40, 45, N'Кроссовки мужские TOFA', NULL),
(N'D268G5', 2, 1, 2, 4, 1, 4399, 3, 36, 41, N'Туфли Rieker женские демисезонные, размер 36, цвет коричневый', NULL),
(N'T324F5', 7, 1, 1, 6, 1, 4699, 2, 36, 41, N'Сапоги замша Цвет: синий', NULL),
(N'K358H6', 6, 1, 1, 4, 2, 599, 20, 40, 45, N'Тапочки мужские син р.41', NULL),
(N'H535R5', 1, 1, 2, 4, 1, 2300, 2, 36, 41, N'Женские Ботинки демисезонные', NULL);

CREATE TABLE dbo.Stock (
    Article nvarchar(20) NOT NULL REFERENCES dbo.Product(Article),
    ShoeSize tinyint NOT NULL,
    Quantity int NOT NULL CHECK(Quantity>=0),
    PRIMARY KEY (Article, ShoeSize)
);
INSERT INTO dbo.Stock (Article, ShoeSize, Quantity) VALUES
(N'А112Т4', 37, 2),
(N'А112Т4', 38, 4),
(N'F635R4', 38, 5),
(N'F635R4', 39, 8),
(N'H782T5', 42, 2),
(N'H782T5', 43, 3),
(N'G783F5', 41, 3),
(N'G783F5', 42, 5),
(N'J384T6', 42, 6),
(N'J384T6', 43, 10),
(N'D572U8', 41, 2),
(N'D572U8', 44, 4),
(N'F572H7', 38, 6),
(N'F572H7', 39, 8),
(N'D329H3', 37, 4),
(N'B320R5', 40, 2),
(N'B320R5', 41, 4),
(N'G432E4', 37, 10),
(N'G432E4', 38, 5),
(N'S213E3', 41, 3),
(N'S213E3', 42, 3),
(N'E482R4', 40, 6),
(N'E482R4', 41, 8),
(N'S634B5', 42, 0),
(N'K345R4', 43, 3),
(N'O754F4', 37, 9),
(N'O754F4', 38, 9),
(N'G531F4', 38, 4),
(N'G531F4', 39, 5),
(N'J542F5', 41, 0),
(N'B431R5', 42, 5),
(N'P764G4', 38, 10),
(N'P764G4', 39, 5),
(N'C436G5', 39, 4),
(N'C436G5', 40, 5),
(N'F427R5', 37, 5),
(N'F427R5', 38, 6),
(N'N457T5', 38, 6),
(N'N457T5', 39, 7),
(N'D364R4', 37, 5),
(N'S326R5', 42, 7),
(N'S326R5', 43, 8),
(N'L754R4', 38, 7),
(N'M542T5', 42, 3),
(N'D268G5', 36, 6),
(N'D268G5', 37, 6),
(N'T324F5', 38, 5),
(N'K358H6', 41, 2),
(N'H535R5', 37, 3),
(N'H535R5', 38, 4);

CREATE TABLE dbo.PickupPoint (
    PickupPointID int NOT NULL,
    PostalCode char(6) NOT NULL,
    City nvarchar(80) NOT NULL,
    Street nvarchar(120) NOT NULL,
    House nvarchar(20) NULL,
    PRIMARY KEY (PickupPointID)
);
INSERT INTO dbo.PickupPoint (PickupPointID, PostalCode, City, Street, House) VALUES
(1, N'420151', N'г. Лесной', N'ул. Вишневая', N'32'),
(2, N'125061', N'г. Лесной', N'ул. Подгорная', N'8'),
(3, N'630370', N'г. Лесной', N'ул. Шоссейная', N'24'),
(4, N'400562', N'г. Лесной', N'ул. Зеленая', N'32'),
(5, N'614510', N'г. Лесной', N'ул. Маяковского', N'47'),
(6, N'410542', N'г. Лесной', N'ул. Светлая', N'46'),
(7, N'620839', N'г. Лесной', N'ул. Цветочная', N'8'),
(8, N'443890', N'г. Лесной', N'ул. Коммунистическая', N'1'),
(9, N'603379', N'г. Лесной', N'ул. Спортивная', N'46'),
(10, N'603721', N'г. Лесной', N'ул. Гоголя', N'41'),
(11, N'410172', N'г. Лесной', N'ул. Северная', N'13'),
(12, N'614611', N'г. Лесной', N'ул. Молодежная', N'50'),
(13, N'454311', N'г. Лесной', N'ул. Новая', N'19'),
(14, N'660007', N'г. Лесной', N'ул. Октябрьская', N'19'),
(15, N'603036', N'г. Лесной', N'ул. Садовая', N'4'),
(16, N'394060', N'г. Лесной', N'ул. Фрунзе', N'43'),
(17, N'410661', N'г. Лесной', N'ул. Школьная', N'50'),
(18, N'625590', N'г. Лесной', N'ул. Коммунистическая', N'20'),
(19, N'625683', N'г. Лесной', N'ул. 8 Марта', NULL),
(20, N'450983', N'г. Лесной', N'ул. Комсомольская', N'26'),
(21, N'394782', N'г. Лесной', N'ул. Чехова', N'3'),
(22, N'603002', N'г. Лесной', N'ул. Дзержинского', N'28'),
(23, N'450558', N'г. Лесной', N'ул. Набережная', N'30'),
(24, N'344288', N'г. Лесной', N'ул. Чехова', N'1'),
(25, N'614164', N'г. Лесной', N'ул. Степная', N'30'),
(26, N'394242', N'г. Лесной', N'ул. Коммунистическая', N'43'),
(27, N'660540', N'г. Лесной', N'ул. Солнечная', N'25'),
(28, N'125837', N'г. Лесной', N'ул. Шоссейная', N'40'),
(29, N'125703', N'г. Лесной', N'ул. Партизанская', N'49'),
(30, N'625283', N'г. Лесной', N'ул. Победы', N'46'),
(31, N'614753', N'г. Лесной', N'ул. Полевая', N'35'),
(32, N'426030', N'г. Лесной', N'ул. Маяковского', N'44'),
(33, N'450375', N'г. Лесной', N'ул. Клубная', N'44'),
(34, N'625560', N'г. Лесной', N'ул. Некрасова', N'12'),
(35, N'630201', N'г. Лесной', N'ул. Комсомольская', N'17'),
(36, N'190949', N'г. Лесной', N'ул. Мичурина', N'26');

CREATE TABLE dbo.OrderStatus (
    OrderStatusID int NOT NULL,
    Name nvarchar(100) NOT NULL UNIQUE,
    PRIMARY KEY (OrderStatusID)
);
INSERT INTO dbo.OrderStatus (OrderStatusID, Name) VALUES
(1, N'Завершен'),
(2, N'Новый ');

CREATE TABLE dbo.SalesOrder (
    SalesOrderID int NOT NULL,
    AppUserID int NOT NULL REFERENCES dbo.AppUser(AppUserID),
    PickupPointID int NOT NULL REFERENCES dbo.PickupPoint(PickupPointID),
    OrderStatusID int NOT NULL REFERENCES dbo.OrderStatus(OrderStatusID),
    OrderDate date NULL,
    DeliveryDate date NOT NULL,
    PickupCode nvarchar(12) NOT NULL,
    ImportNote nvarchar(150) NULL,
    CHECK(DeliveryDate>=OrderDate),
    PRIMARY KEY (SalesOrderID)
);
INSERT INTO dbo.SalesOrder (SalesOrderID, AppUserID, PickupPointID, OrderStatusID, OrderDate, DeliveryDate, PickupCode, ImportNote) VALUES
(1, 4, 1, 1, N'2025-02-27', N'2025-04-20', N'901', NULL),
(2, 1, 11, 1, N'2022-09-28', N'2025-04-21', N'902', NULL),
(3, 2, 2, 1, N'2025-03-21', N'2025-04-22', N'903', NULL),
(4, 3, 11, 1, N'2025-02-20', N'2025-04-23', N'904', NULL),
(5, 4, 2, 1, N'2025-03-17', N'2025-04-24', N'905', NULL),
(6, 1, 15, 1, N'2025-03-01', N'2025-04-25', N'906', NULL),
(7, 2, 3, 1, NULL, N'2025-04-26', N'907', N'Дата в источнике: 30.02.2025'),
(8, 3, 19, 2, N'2025-03-31', N'2025-04-27', N'908', NULL),
(9, 4, 5, 2, N'2025-04-02', N'2025-04-28', N'909', NULL),
(10, 4, 19, 2, N'2025-04-03', N'2025-04-29', N'910', NULL);

CREATE TABLE dbo.OrderItem (
    SalesOrderID int NOT NULL REFERENCES dbo.SalesOrder(SalesOrderID),
    Article nvarchar(20) NOT NULL REFERENCES dbo.Product(Article),
    Quantity int NOT NULL CHECK(Quantity>0),
    PRIMARY KEY (SalesOrderID, Article)
);
INSERT INTO dbo.OrderItem (SalesOrderID, Article, Quantity) VALUES
(1, N'А112Т4', 2),
(1, N'F635R4', 2),
(2, N'H782T5', 1),
(2, N'G783F5', 1),
(3, N'J384T6', 10),
(3, N'D572U8', 10),
(4, N'F572H7', 5),
(4, N'D329H3', 4),
(5, N'А112Т4', 2),
(5, N'F635R4', 2),
(6, N'H782T5', 1),
(6, N'G783F5', 1),
(7, N'J384T6', 10),
(7, N'D572U8', 10),
(8, N'F572H7', 5),
(8, N'D329H3', 4),
(9, N'B320R5', 5),
(9, N'G432E4', 1),
(10, N'S213E3', 5),
(10, N'E482R4', 5);

ALTER TABLE dbo.Product ADD ProductID int NULL;
GO
WITH Numbered AS (SELECT ProductID,ROW_NUMBER() OVER(ORDER BY Article) AS n FROM dbo.Product)
UPDATE Numbered SET ProductID=n;
ALTER TABLE dbo.Product ALTER COLUMN ProductID int NOT NULL;
ALTER TABLE dbo.Product ADD CONSTRAINT UQ_ProductID UNIQUE(ProductID);
COMMIT;
GO
SELECT (SELECT COUNT(*) FROM dbo.Product) Products, (SELECT COUNT(*) FROM dbo.Stock) Sizes,
(SELECT SUM(Quantity) FROM dbo.Stock) TotalStock, (SELECT COUNT(*) FROM dbo.AppUser) UsersCount,
(SELECT COUNT(*) FROM dbo.PickupPoint) Points, (SELECT COUNT(*) FROM dbo.SalesOrder) OrdersCount,
(SELECT COUNT(*) FROM dbo.OrderItem) Items;

