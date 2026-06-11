# Hướng Dẫn Chạy Database Tại Trường

Do đồ án sử dụng ASP.NET Core Identity, mật khẩu của người dùng (như Admin/Customer) được hash rất phức tạp. Vì vậy, để an toàn, project sử dụng cơ chế `DbInitializer.cs` để tự động tạo tài khoản khi chạy code lần đầu thay vì dùng Script SQL để chèn User.

## Các bước chuẩn bị Database:

**Bước 1: Chạy Migration để tạo cấu trúc bảng**
Mở thư mục `1597_TranMinhNhut_ThucHanhWeb` trong Visual Studio hoặc bằng Terminal, chạy lệnh:
```bash
dotnet ef database update
```
*(Nếu chưa có migration nào, hãy chạy `dotnet ef migrations add InitialCreate` trước)*

**Bước 2: Khôi phục Dữ liệu bán hàng mẫu**
- Mở SQL Server Management Studio (SSMS).
- Mở file `database/RestoreData.sql` trong SSMS.
- Bấm **Execute** (hoặc F5). Thao tác này sẽ chèn Categories và Products mẫu.

**Bước 3: Chạy ứng dụng để sinh dữ liệu Tài khoản (Identity)**
Mở Visual Studio và bấm **F5** để chạy ứng dụng (hoặc chạy lệnh `dotnet run`).
Khi ứng dụng khởi động thành công, nó sẽ tự động chạy hàm `DbInitializer` để thêm:
- Role: **Admin**, **Customer**
- Tài khoản: **admin@store.com** (Password: `Admin@123`)
- Tài khoản: **user@store.com** (Password: `User@123`)

Bạn đã hoàn tất và có thể đăng nhập vào hệ thống!
