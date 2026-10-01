# Chạy thử khi máy chưa cài frontend

Bạn chỉ từng làm backend (.NET / SQL Server) là đủ. Frontend không cần Visual Studio.

Cần 2 phần mềm:

1. .NET 8 SDK — để chạy API
2. Node.js LTS — để chạy giao diện Vue

## 1. Cài Node.js (bắt buộc cho frontend)

1. Vào https://nodejs.org
2. Tải bản **LTS** (nút xanh, ví dụ 22.x), cài Next → Next như phần mềm bình thường.
3. **Tắt hết cửa sổ Command Prompt / PowerShell đang mở**, mở lại cái mới.
4. Gõ:

```bat
node -v
npm -v
```

Thấy hiện số version là được (ví dụ `v22.x`, `10.x`).

## 2. Cài .NET 8 nếu máy chưa có

https://dotnet.microsoft.com/download/dotnet/8.0  
Chọn **SDK 8.0**. Kiểm tra:

```bat
dotnet --version
```

## 3. Chạy backend trước

Mở **Terminal 1**:

```bat
cd đường-dẫn-tới\web-starter\backend\Api
dotnet run
```

Lần đầu sẽ tải NuGet, chờ 1–2 phút. Xong sẽ thấy đang listen `http://localhost:5080`.

Thử trên trình duyệt: http://localhost:5080/swagger  
Thấy Swagger là API sống.

Chưa cài SQL Server: để nguyên `appsettings.json` (`Provider: InMemory`). Đừng đụng SQL lúc mới test.

## 4. Chạy frontend

Mở **Terminal 2** (để Terminal 1 vẫn chạy):

```bat
cd đường-dẫn-tới\web-starter\frontend
npm install
npm run dev
```

`npm install` chỉ làm **một lần** (hoặc khi đổi package.json). Lần đầu vài phút.

Khi hiện:

```
Local: http://localhost:5173
```

mở đúng địa chỉ đó trên Chrome.

## 5. Đăng nhập thử

| Ai | Email | Mật khẩu | Sẽ vào |
|---|---|---|---|
| Admin | admin@school.test | Admin@123 | /admin |
| Giảng viên | gv@school.test | Gv@123 | /admin |
| Học viên | sv@school.test | Sv@123 | /hoc |

Test nhanh:

1. Login admin → Khóa học → mở khóa mẫu TIN101 → thêm bài hoặc upload mp4 nhỏ.
2. Logout → login `sv@school.test` → Vào học → bấm khóa → xem video.

## Lỗi hay gặp

**`npm` không phải lệnh**  
Chưa cài Node, hoặc chưa mở lại cửa sổ lệnh sau khi cài.

**Trang trắng / Network Error**  
Backend Terminal 1 chưa chạy, hoặc không còn ở cổng 5080.

**`dotnet` không phải lệnh**  
Chưa cài SDK 8, hoặc chưa mở lại cửa sổ lệnh.

**Cổng 5173 / 5080 đã dùng**  
Tắt app khác đang chiếm cổng, hoặc đổi port trong `vite.config.js` / `launchSettings.json`.

Không cần cài Vue, Vuetify, hay “theme” gì thêm. `npm install` tự kéo hết.
