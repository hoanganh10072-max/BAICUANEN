# Chạy dự án bằng Visual Studio Code và MySQL/phpMyAdmin

Dự án đã được chuyển từ ASP.NET MVC 5 + SQL Server sang ASP.NET Core 10 + MySQL. Máy không còn cần IIS Express hay SQL Server/SSMS để chạy website.

## 1. Chuẩn bị

- Cài .NET 10 SDK.
- Cài MySQL 8 hoặc XAMPP (bật **MySQL** và **Apache** nếu dùng phpMyAdmin của XAMPP).
- Cài Visual Studio Code (biểu tượng màu xanh).
- Trong VS Code, cài extension **C# Dev Kit**. Extension MySQL được gợi ý thêm nhưng không bắt buộc nếu quản lý dữ liệu bằng phpMyAdmin.

## 2. Tạo dữ liệu bằng phpMyAdmin

1. Mở `http://localhost/phpmyadmin`.
2. Chọn tab **Import/Nhập**.
3. Chọn file `Database.sql` ở thư mục gốc dự án.
4. Bấm **Import/Thực hiện**. Script sẽ tạo database `webcuanen`, các bảng và dữ liệu mẫu.

> Khi chạy lại `Database.sql`, các bảng hiện có sẽ bị tạo lại. Hãy sao lưu dữ liệu thật trước khi import lại.

## 3. Cấu hình tài khoản MySQL

Mở `webcuanen/appsettings.json` và sửa chuỗi kết nối nếu MySQL của bạn có mật khẩu:

```json
"WebCuaNenDB": "Server=localhost;Port=3306;Database=webcuanen;User ID=root;Password=MAT_KHAU_CUA_BAN;Character Set=utf8mb4;"
```

XAMPP mặc định thường dùng tài khoản `root` và mật khẩu trống, nên cấu hình có sẵn có thể dùng ngay.

## 4. Mở và chạy trong VS Code

1. Mở file `BAICUANEN.code-workspace` bằng Visual Studio Code.
2. Chờ VS Code restore gói NuGet.
3. Nhấn `F5`, chọn **Chạy webcuanen (.NET)** nếu được hỏi.
4. Website mở tại `http://localhost:5080`.

Cách chạy bằng Terminal trong VS Code:

```powershell
cd webcuanen
dotnet restore
dotnet run --launch-profile http
```

## Tài khoản mẫu

- Quản trị: `http://localhost:5080/Admin/Account/Login`
- Admin: `admin` / `admin123`
- Người dùng: `user1` / `123456`

Các mật khẩu mẫu đang lưu dạng văn bản để giữ đúng phạm vi bài tập ban đầu. Với website triển khai thật, cần đổi sang mật khẩu băm và không đưa mật khẩu MySQL thật lên Git.
