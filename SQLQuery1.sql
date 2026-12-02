USE [2500013179];

DELETE FROM OrderDetails;
DELETE FROM Orders;
DELETE FROM Products;
DBCC CHECKIDENT ('Products', RESEED, 0);

INSERT INTO Products (ProductName, Price, Description) VALUES
(N'Trà sữa trân châu đen', 35000, N'Trà đen pha sữa béo, kèm trân châu đen dai mềm nấu mỗi ngày.'),
(N'Trà sữa matcha', 40000, N'Bột matcha Nhật pha cùng sữa tươi, vị thanh và hơi đắng nhẹ.'),
(N'Trà sữa khoai môn', 38000, N'Khoai môn nghiền mịn kết hợp trà sữa, thơm béo.'),
(N'Hồng trà sữa', 30000, N'Hồng trà đậm vị pha sữa, uống lạnh rất hợp.'),
(N'Trà sữa socola', 38000, N'Socola đậm đà hòa cùng trà sữa, phủ kem cheese phía trên.');

SELECT COUNT(*) AS SoSanPham FROM Products;