# Đăng nhập / đăng ký / quyền — đặc tả

Một API, một SQL, một frontend, hai khu màn hình.

## Trang nào được vào không cần login

| URL | Được làm |
|---|---|
| `/` | Xem quảng cáo khóa (tên, tóm tắt). Bấm “Vào học” mà chưa login → `/login?next=...` |
| `/login` `/dang-ky` | Form. Đã login rồi thì đẩy về nhà theo role |

Mọi URL khác (`/hoc`, `/hoc/:id`, `/admin`, ...) **bắt token + đúng role**. Gõ tay lên thanh địa chỉ cũng vậy.

## Role

| Role | Vào `/hoc` | Vào `/admin` | Sửa khóa / upload |
|---|---|---|---|
| Student | Có | Không (đẩy `/hoc`) | API 403 |
| Lecturer, Admin | Có | Có | Có (xóa khóa chỉ Admin) |

Frontend chặn URL. Backend vẫn chặn API — không tin giao diện.

## Luồng

1. Trang chủ thấy danh sách khóa public (không video, không quiz).
2. Muốn xem bài → đăng nhập hoặc đăng ký.
3. Đăng ký (test): email + mật khẩu, không trùng email, tài khoản Active / Student.
4. Đăng nhập: sai email/mật khẩu cùng một câu; tài khoản Locked không vào được.
5. Đăng xuất: xóa token + profile, `replace` về `/`, tab khác cũng thoát. Nút Back không xem lại bài đã mở.

## Tình huống phải chặn

- Gõ `/hoc` hoặc `/hoc/{id}` khi chưa login → login, xong trả lại đúng URL đó.
- Gõ `/admin` khi là Student → `/hoc`.
- Hết hạn JWT / 401 → xóa session, về login.
- Đăng xuất rồi Back / bfcache (Safari, nút back) → kiểm tra lại token, đẩy ra.
- Mở 2 tab, một tab logout → tab kia lần gọi API tiếp theo cũng mất quyền.
- Token nhét sẵn vào localStorage giả role → API không nhận role giả, chỉ nhận claim trong JWT do server ký.
- Login/register khi đã có session → không đứng lại form, về nhà theo role.
- Không đưa token lên query string.

## API

- `POST /api/auth/login` anonymous
- `POST /api/auth/register` anonymous, trùng email → 400
- `GET /api/auth/me` bearer
- `GET /api/courses/public` anonymous, chỉ khóa Published, không kèm bài chi tiết
- `GET /api/courses` và `GET /api/courses/{id}` bắt login
- Ghi khóa/bài/upload: Admin hoặc Lecturer
