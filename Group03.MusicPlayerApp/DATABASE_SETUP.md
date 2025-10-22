# 🗄️ HƯỚNG DẪN CẤU HÌNH DATABASE

## 📌 Cấu hình Connection String

Project sử dụng **SQL Server** với connection string được quản lý qua `appsettings.json`.

### Thứ tự ưu tiên (từ cao xuống thấp):
1. **Biến môi trường** `MUSICPLAYERAPP_CONNECTION_STRING` (nếu có)
2. **appsettings.Local.json** (không commit vào Git - dùng cho máy cá nhân)
3. **appsettings.Development.json** (cho môi trường Development)
4. **appsettings.json** (mặc định - LocalDB)

---

## 🚀 Setup nhanh cho các thành viên

### Tùy chọn 1: Dùng LocalDB (Khuyến nghị - không cần cấu hình)
Mặc định project dùng LocalDB, chỉ cần:

```powershell
# Restore packages
dotnet restore

# Chạy app (tự động apply migration)
dotnet run
```

LocalDB đã có sẵn khi cài Visual Studio.

---

### Tùy chọn 2: Dùng SQL Server Express/Standard
Nếu bạn muốn dùng SQL Server instance riêng:

#### Bước 1: Tạo file `appsettings.Local.json`
```powershell
# Copy file mẫu
copy appsettings.Local.json.example appsettings.Local.json
```

#### Bước 2: Sửa connection string trong `appsettings.Local.json`
```json
{
  "ConnectionStrings": {
    "MusicPlayerDb": "Server=.\\SQLEXPRESS;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

**Các ví dụ connection string:**

```jsonc
// SQL Server Express với Windows Authentication
"Server=.\\SQLEXPRESS;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True"

// SQL Server với SQL Authentication
"Server=localhost;Database=MusicPlayerDb;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True"

// SQL Server trên máy khác
"Server=192.168.1.100;Database=MusicPlayerDb;User Id=appuser;Password=YourPassword123!;TrustServerCertificate=True"

// Azure SQL Database
"Server=tcp:yourserver.database.windows.net,1433;Database=MusicPlayerDb;User Id=adminuser;Password=YourPassword123!;Encrypt=True;TrustServerCertificate=False;"
```

#### Bước 3: Chạy app
```powershell
dotnet run
```

App sẽ tự động tạo database và apply migrations.

---

### Tùy chọn 3: Dùng biến môi trường (CI/CD hoặc Production)
```powershell
# PowerShell - tạm thời (chỉ phiên hiện tại)
$env:MUSICPLAYERAPP_CONNECTION_STRING = "Server=.\\SQLEXPRESS;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True"

# PowerShell - vĩnh viễn (User scope)
[System.Environment]::SetEnvironmentVariable('MUSICPLAYERAPP_CONNECTION_STRING', 'Server=.\\SQLEXPRESS;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True', 'User')

# Xóa biến
Remove-Item Env:\MUSICPLAYERAPP_CONNECTION_STRING
```

---

## 🔧 Quản lý Migrations

### Tạo migration mới (khi thay đổi Entity)
```powershell
# Visual Studio Package Manager Console
Add-Migration YourMigrationName

# hoặc .NET CLI
dotnet ef migrations add YourMigrationName
```

### Áp dụng migration thủ công
```powershell
# Visual Studio PMC
Update-Database

# hoặc .NET CLI
dotnet ef database update
```

### Xóa database và tạo lại
```powershell
# Visual Studio PMC
Drop-Database -Force
Update-Database

# hoặc .NET CLI
dotnet ef database drop --force
dotnet ef database update
```

---

## ❓ Troubleshooting

### Lỗi: "A network-related or instance-specific error"
- **Nguyên nhân:** SQL Server chưa cài hoặc service chưa chạy
- **Giải pháp:** 
  - Kiểm tra SQL Server service đã start chưa (SQL Server Configuration Manager)
  - Hoặc dùng LocalDB (không cần service): sửa connection string về LocalDB trong `appsettings.Local.json`

### Lỗi: "Login failed for user"
- **Nguyên nhân:** Username/Password sai hoặc user chưa có quyền
- **Giải pháp:**
  - Kiểm tra lại connection string
  - Dùng `Trusted_Connection=True` (Windows Auth) thay vì SQL Auth nếu được

### Lỗi: "Connection string 'MusicPlayerDb' not found"
- **Nguyên nhân:** File appsettings.json không được copy vào output
- **Giải pháp:** 
  - Kiểm tra `.csproj` có phần `<None Update="appsettings.json"><CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory></None>`
  - Rebuild project

### Database không tạo tự động
- **Nguyên nhân:** Auto-migration bị comment hoặc lỗi
- **Giải pháp:** Chạy thủ công:
  ```powershell
  dotnet ef database update
  ```

---

## 📝 Best Practices cho Team

1. ✅ **KHÔNG commit** `appsettings.Local.json` vào Git
2. ✅ **Dùng LocalDB** cho dev đơn giản (mặc định)
3. ✅ **Dùng appsettings.Local.json** nếu cần custom connection string
4. ✅ **Backup database** trước khi chạy migration mới
5. ✅ **Test migration** trên database dev trước khi merge vào main

---

## 📚 Tài liệu tham khảo

- [EF Core Connection Strings](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-strings)
- [SQL Server LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)
- [EF Core Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
