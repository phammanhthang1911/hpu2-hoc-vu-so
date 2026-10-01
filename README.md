# Học vụ số — starter cho trường

Một website: **trang quản trị** (`/admin`) cho phòng đào tạo / giảng viên, **trang học** (`/hoc`) cho học viên xem video bài giảng.

## Frontend nói chuyện với backend thế nào

Đây là phần bạn chưa làm hồi làm backend-only.

```
Trình duyệt (Vue)
   |  axios gọi /api/...
   |  Vite proxy chuyển sang cổng 5080
   v
API .NET (Controllers)
   |  JWT trong header Authorization: Bearer ...
   v
Business → Repository → SQL Server (hoặc InMemory lúc dev)
```

Luồng đăng nhập:

1. Form login gọi `POST /api/auth/login` `{ email, password }`
2. Backend trả `{ success, data: { accessToken, role, ... } }`
3. Frontend cất token vào `localStorage`
4. Mọi request sau gắn `Authorization: Bearer <token>` (xem `src/api/gateway/http.js`)
5. Router nhìn `role`: Admin/Lecturer → `/admin`, Student → `/hoc`

Upload video:

1. Admin chọn file → `POST /api/uploads/video` (multipart)
2. Backend lưu `wwwroot/uploads/videos/...` trả path `/uploads/videos/xxx.mp4`
3. Path đó ghi vào bài giảng; trang học phát `<video src="...">`
4. Vite proxy `/uploads` sang API nên file xem được lúc `npm run dev`

## Chạy

```bash
cd backend/Api
dotnet run
# http://localhost:5080/swagger

cd frontend
npm install
npm run dev
# http://localhost:5173
```

Tài khoản seed:

- Admin: admin@school.test / Admin@123 → /admin
- Giảng viên: gv@school.test / Gv@123 → /admin
- Học viên: sv@school.test / Sv@123 → /hoc

## Bật SQL Server (như chỗ cũ)

Trong `backend/Api/appsettings.json` đổi:

- Database.Provider = SqlServer
- ConnectionStrings.Default = Server=localhost;Database=SchoolLms;User Id=sa;Password=...;TrustServerCertificate=True;Encrypt=False

EnsureCreated sẽ tạo bảng nếu DB trống. Dev chưa cài SQL: để Provider = InMemory.

## Việc chưa làm (cố ý)

- Phân quyền theo khoa
- Bài tập / điểm danh
- CDN video lớn — hiện lưu ổ đĩa server
