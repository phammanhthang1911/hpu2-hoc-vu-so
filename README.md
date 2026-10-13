# Học vụ số HPU2

Ứng dụng quản lý khóa học và bài giảng, gồm API ASP.NET Core và giao diện Vue.

## Công nghệ

- Backend: .NET 8, ASP.NET Core Web API, Entity Framework Core
- Database: SQL Server
- Frontend: Vue 3, Vite, Vuetify

## Cấu trúc dự án

```text
backend/
  Api/             HTTP controllers, cấu hình ứng dụng và điểm khởi chạy
  Business/        Nghiệp vụ và interface repository
  Repository/      Truy vấn và thao tác dữ liệu bằng Entity Framework Core
  Models/          Entity, DbContext, request và response models
  Infrastructure/  Cấu hình database và đăng ký dependency injection
  database/        Script tạo database và schema
frontend/
  src/             Giao diện, router, state và API client
```

Business phụ thuộc vào interface repository; Repository triển khai các interface đó. Infrastructure đăng ký implementation và cấu hình database.

## Yêu cầu

- .NET 8 SDK
- Node.js phiên bản LTS
- SQL Server

## Cấu hình database

1. Chạy `backend/database/01_schema.sql` trên SQL Server để tạo database `Hpu2HocVuSo` và các bảng.
2. Cấu hình connection string cho API. Có thể đặt trong `backend/Api/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Database=Hpu2HocVuSo;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False"
  }
}
```

Thay `Server` và phương thức xác thực cho phù hợp với môi trường của bạn. Không đưa mật khẩu hoặc thông tin xác thực thật vào source control.

API mặc định dùng SQL Server. Nếu cấu hình `Database:Provider` khác `SqlServer`, ứng dụng dùng EF Core InMemory; dữ liệu InMemory không được lưu sau khi API dừng.

## Chạy ứng dụng

Mở hai terminal từ thư mục gốc dự án.

Terminal 1 — API:

```powershell
dotnet run --project backend/Api/Api.csproj
```

API mặc định chạy tại `http://localhost:5080`. Swagger có tại `http://localhost:5080/swagger`.

Terminal 2 — frontend:

```powershell
cd frontend
npm ci
npm run dev
```

Vite chạy tại `http://localhost:5173` và chuyển tiếp `/api` cùng `/uploads` tới API trên cổng `5080`.

Để kiểm tra bản frontend production:

```powershell
cd frontend
npm ci
npm run build
```

## API chính

- `POST /api/auth/login`, `POST /api/auth/register`
- `GET /api/auth/me`, `GET /api/auth/lecturers`
- `GET /api/courses/public`, `GET /api/courses`, `GET /api/courses/{id}`
- Các thao tác tạo, cập nhật, xóa khóa học và bài giảng tại `/api/courses`
- `POST /api/uploads/video`

Các endpoint quản trị yêu cầu JWT và vai trò phù hợp. Học viên có thể đăng ký qua giao diện; tài khoản quản trị và giảng viên cần được cấp riêng.
