-- Chạy trong SSMS, kết nối instance SQL của máy bạn.
-- Chỉ tạo database trống. Bảng do API tạo lần đầu (EnsureCreated).

IF DB_ID(N'Hpu2HocVuSo') IS NULL
BEGIN
    CREATE DATABASE Hpu2HocVuSo;
END
GO

USE Hpu2HocVuSo;
GO
