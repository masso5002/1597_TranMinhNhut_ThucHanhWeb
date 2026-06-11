/*
    HƯỚNG DẪN CHẠY SCRIPT KHÔI PHỤC DỮ LIỆU
    1. Đảm bảo bạn đã chạy Update-Database từ Visual Studio hoặc .NET CLI trước để tạo cấu trúc bảng (schema).
    2. Mở file này trong SQL Server Management Studio (SSMS).
    3. Chọn đúng database là: WebBanHangDB
    4. Bấm Execute (hoặc F5) để chạy.
    
    LƯU Ý: Script này chỉ xóa dữ liệu liên quan đến bán hàng (Product, Category, Order, OrderDetail) và insert lại.
    Tài khoản Identity (AspNetUsers, AspNetRoles) sẽ được tự động tạo qua DbInitializer.cs khi chạy ứng dụng lần đầu.
*/

USE [WebBanHangDB];
GO

-- Xóa dữ liệu cũ theo thứ tự để tránh lỗi khóa ngoại
PRINT N'Đang xóa dữ liệu cũ...';

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'OrderDetails')
BEGIN
    DELETE FROM [OrderDetails];
END

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Orders')
BEGIN
    DELETE FROM [Orders];
END

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'ProductImages')
BEGIN
    DELETE FROM [ProductImages];
END

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    DELETE FROM [Products];
END

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
BEGIN
    DELETE FROM [Categories];
END
GO

-- Chèn dữ liệu danh mục
PRINT N'Đang chèn dữ liệu Categories...';
SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([Id], [Name])
VALUES 
(1, N'Điện thoại'),
(2, N'Laptop'),
(3, N'Đồng hồ thông minh'),
(4, N'Phụ kiện');
SET IDENTITY_INSERT [Categories] OFF;
GO

-- Chèn dữ liệu sản phẩm
PRINT N'Đang chèn dữ liệu Products...';
SET IDENTITY_INSERT [Products] ON;
INSERT INTO [Products] ([Id], [Name], [Price], [OldPrice], [Description], [ImageUrl], [CategoryId])
VALUES 
(1, N'iPhone 15 Pro Max 256GB', 34990000, 38990000, N'Điện thoại thông minh cao cấp nhất của Apple với thiết kế Titanium mới.', N'/images/ip15pm.jpg', 1),
(2, N'Samsung Galaxy S24 Ultra', 33990000, 36990000, N'Flagship mới nhất của Samsung với bút S-Pen và AI tích hợp.', N'/images/s24ultra.jpg', 1),
(3, N'MacBook Air M2 13 inch', 24990000, 27990000, N'Laptop siêu mỏng nhẹ, pin cực trâu với chip Apple M2.', N'/images/macairm2.jpg', 2),
(4, N'Laptop Asus ROG Strix G15', 28990000, 30990000, N'Laptop gaming với thiết kế cá tính, tản nhiệt tốt.', N'/images/asusrog.jpg', 2),
(5, N'Apple Watch Series 9', 10490000, 11490000, N'Đồng hồ thông minh thế hệ mới, hỗ trợ double tap.', N'/images/applewatch9.jpg', 3),
(6, N'Tai nghe AirPods Pro 2', 6190000, 6990000, N'Tai nghe chống ồn chủ động tốt nhất từ Apple.', N'/images/airpodspro2.jpg', 4);
SET IDENTITY_INSERT [Products] OFF;
GO

-- Chèn dữ liệu đơn hàng mẫu (Tùy chọn)
PRINT N'Đang chèn dữ liệu Orders mẫu...';
-- Do UserId được liên kết khóa ngoại với AspNetUsers, để tránh lỗi nếu chưa có user chúng tôi để ở dạng commented-out mẫu dưới đây:
-- SET IDENTITY_INSERT [Orders] ON;
-- INSERT INTO [Orders] ([Id], [UserId], [CustomerName], [CustomerEmail], [CustomerPhone], [ShippingAddress], [Notes], [OrderDate], [TotalPrice], [Status])
-- VALUES (1, NULL, N'Nguyễn Văn A', 'user@store.com', '0901234567', N'123 Đường ABC, Quận 1, TP.HCM', N'Giao hàng ngoài giờ hành chính', GETDATE(), 34990000, 'Pending');
-- SET IDENTITY_INSERT [Orders] OFF;
GO

PRINT N'Khôi phục dữ liệu thành công!';
GO

-- Kiểm tra kết quả
SELECT COUNT(*) AS [Total Categories] FROM Categories;
SELECT COUNT(*) AS [Total Products] FROM Products;
SELECT COUNT(*) AS [Total Orders] FROM Orders;
SELECT COUNT(*) AS [Total OrderDetails] FROM OrderDetails;
GO
