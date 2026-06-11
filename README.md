# Đồ Án Web Bán Hàng ASP.NET Core MVC (Bài 3 - 5)

Website bán hàng được xây dựng bằng ASP.NET Core MVC, Entity Framework Core và Identity.

## Tính năng đã hoàn thành:
1. **Bài 3**: Chuyển đổi Model sang EF Core. Triển khai chức năng CRUD (Product, Category) với cơ sở dữ liệu thật.
2. **Bài 4**: Tích hợp ASP.NET Core Identity. Xây dựng trang Đăng ký, Đăng nhập, Đăng xuất. Tạo Area Admin có bảo mật (chỉ tài khoản có Role Admin mới vào được).
3. **Bài 5**: Hoàn thiện Giỏ hàng dùng Session. Xây dựng tính năng thanh toán (Checkout) và lưu đơn hàng (Order, OrderDetail) vào database (yêu cầu đăng nhập).

## Yêu cầu môi trường
- .NET 8.0 SDK
- SQL Server

## Cấu hình Database
Sửa chuỗi kết nối trong `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=WebBanHangDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

## Cách chạy Migration & Tạo Database
1. Mở Terminal / Developer Command Prompt.
2. Gõ `dotnet ef migrations add InitialCreate`
3. Gõ `dotnet ef database update`

## Dữ liệu Mẫu và Khôi phục
1. **Mở SQL Server Management Studio**, chạy file `database/RestoreData.sql` để có ngay danh mục và sản phẩm mẫu.
2. **Khi ứng dụng chạy lần đầu tiên**, `DbInitializer` sẽ tự động tạo các Role và Account mẫu.

### Tài khoản Test
- **Admin**: `admin@store.com` | Mật khẩu: `Admin@123`
- **Khách hàng**: `user@store.com` | Mật khẩu: `User@123`

## Cách chạy ứng dụng
```bash
dotnet build
dotnet run
```
Mở trình duyệt: `https://localhost:5001` (hoặc theo cấu hình cổng của bạn).
