
CREATE DATABASE [2500013179];
GO
USE [2500013179];
GO

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(64) NOT NULL,
    FullName NVARCHAR(100) NOT NULL
);

CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,0) NOT NULL,
    Description NVARCHAR(500) NULL
);

CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL REFERENCES Users(UserId),
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(12,0) NOT NULL
);

CREATE TABLE OrderDetails (
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL REFERENCES Orders(OrderId),
    ProductId INT NOT NULL REFERENCES Products(ProductId),
    UnitPrice DECIMAL(10,0) NOT NULL,
    Quantity INT NOT NULL DEFAULT 1
);
GO

-- Tai khoan mau: user1 / 123456 (mat khau bam SHA-256, dang hex thuong)
INSERT INTO Users (Username, PasswordHash, FullName) VALUES
(N'user1', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2)), N'Nguyễn Văn A');

INSERT INTO Products (ProductName, Price, Description) VALUES
(N'Trà sữa trân châu đen', 35000, N'Trà đen pha sữa béo, kèm trân châu đen dai mềm nấu mỗi ngày.'),
(N'Trà sữa matcha', 40000, N'Bột matcha Nhật pha cùng sữa tươi, vị thanh và hơi đắng nhẹ.'),
(N'Trà sữa khoai môn', 38000, N'Khoai môn nghiền mịn kết hợp trà sữa, thơm béo.'),
(N'Hồng trà sữa', 30000, N'Hồng trà đậm vị pha sữa, uống lạnh rất hợp.'),
(N'Trà sữa socola', 38000, N'Socola đậm đà hòa cùng trà sữa, phủ kem cheese phía trên.');
GO
select * from Products