# Kết nối SQL Server

Dữ liệu thật nằm ở database `Hpu2HocVuSo`. Tắt `dotnet run` không mất dữ liệu.

## 1. Tạo database

Mở SSMS → New Query, chạy file:

`backend/database/00_create_database.sql`

Hoặc gõ:

```sql
CREATE DATABASE Hpu2HocVuSo;
```

## 2. Chuỗi kết nối

Trong `Api/appsettings.json` hiện dùng Windows Authentication:

```
Server=localhost;Database=Hpu2HocVuSo;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False
```

Đổi `Server=` cho đúng máy bạn:

| Instance hay gặp | Server= |
|---|---|
| SQL mặc định | `localhost` |
| SQL Express | `.\\SQLEXPRESS` |
| LocalDB | `(localdb)\\MSSQLLocalDB` |
| Có port | `localhost,1433` |

Dùng `sa` thì thay cả chuỗi:

```
Server=localhost;Database=Hpu2HocVuSo;User Id=sa;Password=MAT_KHAU;TrustServerCertificate=True;Encrypt=False
```

`Provider` phải là `SqlServer`.

## 3. Chạy API

Ctrl+C cửa sổ cũ rồi:

```powershell
cd D:\web-starter\web-starter\backend\Api
dotnet run
```

Lần đầu API tự tạo bảng + seed admin/gv/sv nếu DB trống.

SSMS: refresh `Hpu2HocVuSo` → Tables sẽ thấy `Users`, `Courses`, `Lessons`, ...

## Lỗi hay gặp

- `Cannot open database` — chưa CREATE DATABASE.
- `network-related or instance-specific` — sai tên Server, hoặc service SQL chưa Start (services.msc → SQL Server).
- `Login failed` — đang Trusted_Connection mà instance chỉ nhận sa, hoặc ngược lại.
