# Quy trình Bình dân học vụ số (chuẩn nghiệp vụ)

Lấy từ demo PHP của sếp, cài trên .NET. PHP không dùng.

## Vai trò

- **Admin**: khóa học, bài, quiz, tài khoản, cấu hình (điểm đạt, tự đăng ký).
- **Lecturer**: soạn khóa / bài / video thuộc phạm vi được giao (bước sau siết quyền).
- **Student**: học theo lộ trình, xem bài đã mở, làm quiz.

Tài khoản có `Status`: Active | Locked. Tự đăng ký mặc định **tắt**; nếu bật thì tài khoản mới **Locked** chờ Admin mở.

## Luồng học (cố định — chức năng mới phải bám)

```
Lộ trình (LearningPath)
  └── gồm nhiều Khóa (Course) theo thứ tự
        └── Khóa gồm nhiều Bài (Lesson) theo SortOrder
              ├── Nội dung: mục tiêu, tình huống, thực hành, nguồn
              ├── Video: VideoUrl/Path + % xem bắt buộc
              └── Quiz: câu hỏi + phương án, 1 đáp án đúng
```

1. Bài **đầu tiên** của khóa published: mở sẵn.
2. Học viên vào bài → ghi Progress = Started.
3. Nếu bài có video và `VideoRequiredPercent` > 0: phải ghi nhận xem đủ % (VideoProgress).
4. Nộp quiz → lưu QuizAttempt. `BestScore` cập nhật nếu cao hơn.
5. Đạt `Settings.QuizPassScore` (mặc định 70) → Progress = Completed, **mở bài kế**.
6. Bài không có quiz: Admin mới được đánh dấu hoàn thành (không tự complete).

## Cấu hình hệ thống (Settings)

- SiteTitle, SiteNotice
- AllowRegistration (0/1)
- AllowedEmailDomain (vd hpu2.edu.vn)
- QuizPassScore (70)
- PrivacyRetentionMonths

## Việc thêm chức năng sau

Không nhét cột lung tung. Hỏi: thuộc **User / Path / Course / Lesson / Quiz / Progress / Audit** chỗ nào?  
Thêm entity hoặc bảng nối, rồi Service + API + trang. Giữ nguyên 6 bước trên.
