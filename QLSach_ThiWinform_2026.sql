IF DB_ID(N'QLSach_ThiWinform_2026') IS NULL
BEGIN
    CREATE DATABASE [QLSach_ThiWinform_2026];
END
GO

USE [QLSach_ThiWinform_2026];
GO

IF OBJECT_ID(N'dbo.TheLoai', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TheLoai
    (
        MaTL CHAR(2) NOT NULL PRIMARY KEY,
        TenTL NVARCHAR(30) NOT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Sach', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sach
    (
        MaSach CHAR(6) NOT NULL PRIMARY KEY,
        TenSach NVARCHAR(30) NOT NULL,
        NgayXuatBan DATETIME NOT NULL,
        MaTL CHAR(2) NOT NULL,
        CONSTRAINT FK_Sach_TheLoai FOREIGN KEY (MaTL) REFERENCES dbo.TheLoai(MaTL)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TheLoai)
BEGIN
    INSERT INTO dbo.TheLoai (MaTL, TenTL) VALUES
        ('KH', N'Khoa học'),
        ('KT', N'Kinh tế'),
        ('NN', N'Ngoại ngữ'),
        ('TH', N'Tin học'),
        ('VH', N'Văn học');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Sach)
BEGIN
    INSERT INTO dbo.Sach (MaSach, TenSach, NgayXuatBan, MaTL) VALUES
        ('S00001', N'Lập trình C# căn bản', '20230515', 'TH'),
        ('S00002', N'Cơ sở dữ liệu SQL Server', '20240120', 'TH'),
        ('S00003', N'Dế Mèn phiêu lưu ký', '20210810', 'VH'),
        ('S00004', N'Tắt đèn', '20200312', 'VH'),
        ('S00005', N'English Grammar in Use', '20221105', 'NN'),
        ('S00006', N'Kinh tế học đại cương', '20230901', 'KT');
END
GO
