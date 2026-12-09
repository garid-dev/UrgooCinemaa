-- =====================================================================
--  Urgoo Cinema - SSMS дээр ажиллуулах script
--  SSMS > Connect: Server name = GARID  (эсвэл localhost, Windows Authentication)
--  Энэ файлыг SSMS дээр нээгээд F5 дарна.
--  (Програм анх ажиллахад бааз, хүснэгт, view-үүд автоматаар үүсдэг тул
--   энэ script-ийг заавал ажиллуулах шаардлагагүй.)
-- =====================================================================

IF DB_ID('UrgooCinemaDB') IS NULL
    CREATE DATABASE UrgooCinemaDB;
GO

USE UrgooCinemaDB;
GO

-- 1. Бүртгүүлсэн хэрэглэгчид
IF OBJECT_ID('Users', 'U') IS NULL
CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Email        NVARCHAR(100),
    FullName     NVARCHAR(100),
    Phone        NVARCHAR(20),
    CreatedAt    DATETIME DEFAULT GETDATE()      -- бүртгүүлсэн огноо
);
GO

-- 2. Захиалгууд
IF OBJECT_ID('Orders', 'U') IS NULL
CREATE TABLE Orders (
    OrderId     INT IDENTITY(1,1) PRIMARY KEY,
    UserId      INT NOT NULL FOREIGN KEY REFERENCES Users(UserId),
    MovieName   NVARCHAR(100) NOT NULL,   -- кино
    HallName    NVARCHAR(50)  NOT NULL,   -- салбар
    SessionTime NVARCHAR(50)  NOT NULL,   -- танхим
    ShowTime    NVARCHAR(50)  NOT NULL,   -- цаг
    Seats       NVARCHAR(MAX) NOT NULL,   -- суудлууд
    SeatCount   INT NOT NULL,
    TotalAmount DECIMAL(10,2) NOT NULL,
    OrderDate   DATETIME DEFAULT GETDATE() -- захиалсан огноо
);
GO

-- 3. Хэн юу захиалсан
CREATE OR ALTER VIEW vw_Zahialga AS
SELECT  o.OrderId      AS ZahialgaId,
        u.FullName     AS Zahialagch,
        u.Username     AS Username,
        u.Phone        AS Utas,
        o.MovieName    AS Kino,
        o.HallName     AS Salbar,
        o.SessionTime  AS Tanhim,
        o.ShowTime     AS Tsag,
        REPLACE(REPLACE(REPLACE(o.Seats, '[', ''), ']', ''), '"', '') AS Suudal,
        o.SeatCount    AS TasalbarToo,
        o.TotalAmount  AS NiitDun,
        o.OrderDate    AS ZahialsanOgnoo
FROM Orders o
JOIN Users u ON u.UserId = o.UserId;
GO

-- 4. Хэн хэзээ бүртгүүлсэн (+ хэдэн захиалга хийсэн)
CREATE OR ALTER VIEW vw_Burtgel AS
SELECT  u.UserId,
        u.FullName   AS Ner,
        u.Username,
        u.Email,
        u.Phone      AS Utas,
        u.CreatedAt  AS BurtguulsenOgnoo,
        COUNT(o.OrderId)               AS ZahialgiinToo,
        ISNULL(SUM(o.TotalAmount), 0)  AS NiitTolsun
FROM Users u
LEFT JOIN Orders o ON o.UserId = u.UserId
GROUP BY u.UserId, u.FullName, u.Username, u.Email, u.Phone, u.CreatedAt;
GO

-- =====================================================================
--  ХАРАХ:
-- =====================================================================
SELECT * FROM vw_Burtgel  ORDER BY BurtguulsenOgnoo DESC;   -- бүртгүүлсэн хүмүүс
SELECT * FROM vw_Zahialga ORDER BY ZahialsanOgnoo DESC;     -- хэн юу захиалсан
