-- =============================================
-- Script: T?o Database Qu?n Lý Quán ?n
-- Version: 1.1 (Thêm b?ng User)
-- Date: 2024
-- =============================================

USE master;
GO

-- Xóa database c? n?u t?n t?i
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'QuanLyQuanAn')
BEGIN
    ALTER DATABASE QuanLyQuanAn SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyQuanAn;
END
GO

-- T?o database m?i
CREATE DATABASE QuanLyQuanAn;
GO

USE QuanLyQuanAn;
GO

-- =============================================
-- B?ng: Users (Tài kho?n ng??i dùng)
-- =============================================
CREATE TABLE Users
(
    MaUser INT IDENTITY(1,1) PRIMARY KEY,
    TaiKhoan NVARCHAR(50) NOT NULL,
    MatKhau NVARCHAR(255) NOT NULL,
    HoTen NVARCHAR(200) NULL,
    Email NVARCHAR(100) NULL,
    SoDienThoai NVARCHAR(15) NULL,
    VaiTro NVARCHAR(50) DEFAULT N'NhanVien',
    TrangThai BIT DEFAULT 1,
    NgayTao DATETIME DEFAULT GETDATE(),
    NgayCapNhat DATETIME DEFAULT GETDATE(),
    CONSTRAINT UQ_Users_TaiKhoan UNIQUE(TaiKhoan),
    CONSTRAINT CHK_Users_VaiTro CHECK (VaiTro IN (N'Admin', N'QuanLy', N'NhanVien'))
);
GO

-- =============================================
-- B?ng: DanhMuc (Danh m?c món ?n)
-- =============================================
CREATE TABLE DanhMuc
(
    MaDanhMuc INT IDENTITY(1,1) PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL,
    MauSac NVARCHAR(20) DEFAULT '#64B464',
    MoTa NVARCHAR(500) NULL,
    CONSTRAINT UQ_DanhMuc_TenDanhMuc UNIQUE(TenDanhMuc)
);
GO

-- =============================================
-- B?ng: MonAn
-- =============================================
CREATE TABLE MonAn
(
    MaMonAn INT IDENTITY(1,1) PRIMARY KEY,
    TenMonAn NVARCHAR(200) NOT NULL,
    MaDanhMuc INT NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL DEFAULT 0,
    HinhAnh NVARCHAR(500) NULL,
    MoTa NVARCHAR(1000) NULL,
    TrangThai NVARCHAR(50) DEFAULT N'Còn',
    CONSTRAINT FK_MonAn_DanhMuc FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc),
    CONSTRAINT CHK_MonAn_DonGia CHECK (DonGia >= 0),
    CONSTRAINT CHK_MonAn_TrangThai CHECK (TrangThai IN (N'Còn', N'H?t'))
);
GO

-- =============================================
-- B?ng: Ban (Bàn ?n)
-- =============================================
CREATE TABLE Ban
(
    MaBan INT IDENTITY(1,1) PRIMARY KEY,
    TenBan NVARCHAR(50) NOT NULL,
    SoChoNgoi INT NOT NULL DEFAULT 4,
    TrangThai NVARCHAR(50) DEFAULT N'Tr?ng',
    ViTri NVARCHAR(100) NULL,
    GioVao DATETIME NULL,
    CONSTRAINT UQ_Ban_TenBan UNIQUE(TenBan),
    CONSTRAINT CHK_Ban_SoChoNgoi CHECK (SoChoNgoi > 0),
    CONSTRAINT CHK_Ban_TrangThai CHECK (TrangThai IN (N'Tr?ng', N'Có khách', N'?ã ??t'))
);
GO

-- =============================================
-- B?ng: KhachHang
-- =============================================
CREATE TABLE KhachHang
(
    MaKhachHang INT IDENTITY(1,1) PRIMARY KEY,
    TenKhachHang NVARCHAR(200) NOT NULL,
    SoDienThoai NVARCHAR(15) NULL,
    Email NVARCHAR(100) NULL,
    DiaChi NVARCHAR(500) NULL,
    NgayDangKy DATETIME DEFAULT GETDATE(),
    DiemTichLuy INT DEFAULT 0,
    CONSTRAINT UQ_KhachHang_SoDienThoai UNIQUE(SoDienThoai)
);
GO

-- =============================================
-- B?ng: HoaDon
-- =============================================
CREATE TABLE HoaDon
(
    MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
    MaBan INT NOT NULL,
    MaKhachHang INT NULL,
    NgayTao DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,0) DEFAULT 0,
    GiamGia DECIMAL(18,0) DEFAULT 0,
    ThanhTien DECIMAL(18,0) DEFAULT 0,
    TrangThai NVARCHAR(50) DEFAULT N'Ch?a thanh toán',
    GhiChu NVARCHAR(500) NULL,
    PhuongThucThanhToan NVARCHAR(50) NULL,
    CONSTRAINT FK_HoaDon_Ban FOREIGN KEY (MaBan) REFERENCES Ban(MaBan),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    CONSTRAINT CHK_HoaDon_TongTien CHECK (TongTien >= 0),
    CONSTRAINT CHK_HoaDon_GiamGia CHECK (GiamGia >= 0),
    CONSTRAINT CHK_HoaDon_ThanhTien CHECK (ThanhTien >= 0),
    CONSTRAINT CHK_HoaDon_TrangThai CHECK (TrangThai IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y'))
);
GO

-- =============================================
-- B?ng: ChiTietHoaDon
-- =============================================
CREATE TABLE ChiTietHoaDon
(
    MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon INT NOT NULL,
    MaMonAn INT NOT NULL,
    SoLuong INT NOT NULL DEFAULT 1,
    DonGia DECIMAL(18,0) NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL,
    GhiChu NVARCHAR(500) NULL,
    ThoiGianGoi DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_ChiTietHoaDon_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),
    CONSTRAINT FK_ChiTietHoaDon_MonAn FOREIGN KEY (MaMonAn) REFERENCES MonAn(MaMonAn),
    CONSTRAINT CHK_ChiTietHoaDon_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CHK_ChiTietHoaDon_DonGia CHECK (DonGia >= 0),
    CONSTRAINT CHK_ChiTietHoaDon_ThanhTien CHECK (ThanhTien >= 0)
);
GO

-- =============================================
-- TRIGGER: T? ??ng tính ThanhTien trong ChiTietHoaDon
-- =============================================
CREATE TRIGGER TRG_ChiTietHoaDon_TinhThanhTien
ON ChiTietHoaDon
AFTER INSERT, UPDATE
AS
BEGIN
    UPDATE ChiTietHoaDon
    SET ThanhTien = SoLuong * DonGia
    WHERE MaChiTiet IN (SELECT MaChiTiet FROM inserted);
END;
GO

-- =============================================
-- TRIGGER: C?p nh?t TongTien và ThanhTien c?a HoaDon khi thay ??i ChiTietHoaDon
-- =============================================
CREATE TRIGGER TRG_ChiTietHoaDon_CapNhatHoaDon
ON ChiTietHoaDon
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    -- C?p nh?t hóa ??n t? các chi ti?t m?i thêm/s?a
    IF EXISTS (SELECT * FROM inserted)
    BEGIN
        UPDATE HoaDon
        SET TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = HoaDon.MaHoaDon),
            ThanhTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = HoaDon.MaHoaDon) - GiamGia
        WHERE MaHoaDon IN (SELECT DISTINCT MaHoaDon FROM inserted);
    END

    -- C?p nh?t hóa ??n t? các chi ti?t b? xóa
    IF EXISTS (SELECT * FROM deleted)
    BEGIN
        UPDATE HoaDon
        SET TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = HoaDon.MaHoaDon),
            ThanhTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = HoaDon.MaHoaDon) - GiamGia
        WHERE MaHoaDon IN (SELECT DISTINCT MaHoaDon FROM deleted);
    END
END;
GO

-- =============================================
-- TRIGGER: C?p nh?t ThanhTien khi thay ??i GiamGia
-- =============================================
CREATE TRIGGER TRG_HoaDon_CapNhatThanhTien
ON HoaDon
AFTER UPDATE
AS
BEGIN
    IF UPDATE(GiamGia)
    BEGIN
        UPDATE HoaDon
        SET ThanhTien = TongTien - GiamGia
        WHERE MaHoaDon IN (SELECT MaHoaDon FROM inserted);
    END
END;
GO

-- =============================================
-- INSERT D? LI?U M?U
-- =============================================

-- Users m?u (m?t kh?u: admin và user123)
INSERT INTO Users (TaiKhoan, MatKhau, HoTen, Email, VaiTro, TrangThai) VALUES
(N'admin', N'admin', N'Qu?n Tr? Viên', N'admin@quanan.com', N'Admin', 1),
(N'quanly', N'quanly123', N'Nguy?n V?n Qu?n Lý', N'quanly@quanan.com', N'QuanLy', 1),
(N'nhanvien1', N'nhanvien123', N'Tr?n Th? Thu', N'nhanvien1@quanan.com', N'NhanVien', 1);
GO

-- Danh m?c món ?n
INSERT INTO DanhMuc (TenDanhMuc, MauSac, MoTa) VALUES
(N'Khai V?', '#FF6B6B', N'Các món ?n khai v?, appetizer'),
(N'Món Chính', '#4ECDC4', N'Món chính, món m?n'),
(N'?n V?t', '#FFE66D', N'Món ?n v?t, snack'),
(N'?? U?ng', '#95E1D3', N'N??c u?ng, ?? u?ng'),
(N'Tráng Mi?ng', '#F38181', N'Món tráng mi?ng, dessert');
GO

-- Món ?n
INSERT INTO MonAn (TenMonAn, MaDanhMuc, DonGia, MoTa, TrangThai) VALUES
-- Khai v?
(N'G?i Cu?n Tôm Th?t', 1, 25000, N'2 cu?n', N'Còn'),
(N'Nem Rán', 1, 30000, N'5 chi?c', N'Còn'),
(N'Salad Tr?n', 1, 35000, N'Salad rau c? t??i', N'Còn'),

-- Món chính
(N'C?m Gà X?i M?', 2, 45000, N'1 ph?n c?m + gà', N'Còn'),
(N'C?m S??n Bì Ch?', 2, 50000, N'1 ph?n', N'Còn'),
(N'Ph? Bò Tái', 2, 55000, N'1 tô', N'Còn'),
(N'Bún Bò Hu?', 2, 50000, N'1 tô', N'Còn'),
(N'Mì Xào H?i S?n', 2, 60000, N'1 ??a', N'Còn'),
(N'L?u Thái', 2, 200000, N'L?u 2-3 ng??i', N'Còn'),
(N'Bò Lúc L?c', 2, 120000, N'1 ??a', N'Còn'),

-- ?n v?t
(N'Khoai Tây Chiên', 3, 25000, N'1 ph?n', N'Còn'),
(N'Gà Rán', 3, 35000, N'3 mi?ng', N'Còn'),
(N'Bánh Tráng Tr?n', 3, 20000, N'1 ph?n', N'Còn'),

-- ?? u?ng
(N'N??c Ng?t Coca', 4, 15000, N'Lon 330ml', N'Còn'),
(N'Trà ?á', 4, 5000, N'1 ly', N'Còn'),
(N'Cà Phê S?a ?á', 4, 20000, N'1 ly', N'Còn'),
(N'Sinh T? B?', 4, 30000, N'1 ly', N'Còn'),
(N'N??c Chanh T??i', 4, 15000, N'1 ly', N'Còn'),
(N'Trà S?a Trân Châu', 4, 25000, N'1 ly', N'Còn'),

-- Tráng mi?ng
(N'Chè Thái', 5, 20000, N'1 chén', N'Còn'),
(N'Kem Chocolate', 5, 25000, N'1 ly', N'Còn'),
(N'Bánh Flan', 5, 15000, N'1 chi?c', N'Còn');
GO

-- Bàn ?n
INSERT INTO Ban (TenBan, SoChoNgoi, TrangThai, ViTri) VALUES
(N'Bàn 01', 4, N'Tr?ng', N'T?ng 1'),
(N'Bàn 02', 4, N'Tr?ng', N'T?ng 1'),
(N'Bàn 03', 6, N'Tr?ng', N'T?ng 1'),
(N'Bàn 04', 4, N'Tr?ng', N'T?ng 1'),
(N'Bàn 05', 2, N'Tr?ng', N'T?ng 1'),
(N'Bàn 06', 4, N'Tr?ng', N'T?ng 2'),
(N'Bàn 07', 4, N'Tr?ng', N'T?ng 2'),
(N'Bàn 08', 6, N'Tr?ng', N'T?ng 2'),
(N'Bàn 09', 8, N'Tr?ng', N'T?ng 2'),
(N'Bàn 10', 4, N'Tr?ng', N'T?ng 2'),
(N'Bàn VIP 1', 10, N'Tr?ng', N'Phòng riêng'),
(N'Bàn VIP 2', 12, N'Tr?ng', N'Phòng riêng');
GO

-- Khách hàng m?u
INSERT INTO KhachHang (TenKhachHang, SoDienThoai, Email, DiaChi, DiemTichLuy) VALUES
(N'Nguy?n V?n A', '0901234567', 'vana@email.com', N'123 ???ng ABC, Q1, TP.HCM', 100),
(N'Tr?n Th? B', '0912345678', 'thib@email.com', N'456 ???ng XYZ, Q2, TP.HCM', 50),
(N'Lê V?n C', '0923456789', 'vanc@email.com', N'789 ???ng DEF, Q3, TP.HCM', 200);
GO

-- Hóa ??n m?u (?ã thanh toán)
INSERT INTO HoaDon (MaBan, MaKhachHang, NgayTao, TongTien, GiamGia, ThanhTien, TrangThai, PhuongThucThanhToan) VALUES
(1, 1, DATEADD(DAY, -1, GETDATE()), 0, 0, 0, N'?ã thanh toán', N'Ti?n m?t'),
(2, 2, DATEADD(DAY, -2, GETDATE()), 0, 0, 0, N'?ã thanh toán', N'Chuy?n kho?n');
GO

-- Chi ti?t hóa ??n m?u
INSERT INTO ChiTietHoaDon (MaHoaDon, MaMonAn, SoLuong, DonGia, ThanhTien, ThoiGianGoi) VALUES
-- Hóa ??n 1
(1, 4, 2, 45000, 90000, DATEADD(DAY, -1, GETDATE())),
(1, 16, 2, 20000, 40000, DATEADD(DAY, -1, GETDATE())),
(1, 14, 2, 15000, 30000, DATEADD(DAY, -1, GETDATE())),

-- Hóa ??n 2
(2, 6, 1, 55000, 55000, DATEADD(DAY, -2, GETDATE())),
(2, 17, 1, 30000, 30000, DATEADD(DAY, -2, GETDATE())),
(2, 20, 1, 20000, 20000, DATEADD(DAY, -2, GETDATE()));
GO

-- =============================================
-- STORED PROCEDURES
-- =============================================

-- L?y thông tin bàn và hóa ??n ch?a thanh toán
CREATE PROCEDURE SP_GetBanVaHoaDon
AS
BEGIN
    SELECT 
        b.MaBan,
        b.TenBan,
        b.SoChoNgoi,
        b.TrangThai,
        b.ViTri,
        b.GioVao,
        h.MaHoaDon,
        h.TongTien,
        h.GiamGia,
        h.ThanhTien
    FROM Ban b
    LEFT JOIN HoaDon h ON b.MaBan = h.MaBan AND h.TrangThai = N'Ch?a thanh toán'
    ORDER BY b.MaBan;
END;
GO

-- Báo cáo doanh thu theo ngày
CREATE PROCEDURE SP_BaoCaoDoanhThu
    @TuNgay DATE,
    @DenNgay DATE
AS
BEGIN
    SELECT 
        CAST(NgayTao AS DATE) AS Ngay,
        COUNT(MaHoaDon) AS SoHoaDon,
        SUM(TongTien) AS TongDoanhThu,
        SUM(GiamGia) AS TongGiamGia,
        SUM(ThanhTien) AS DoanhThuThucTe
    FROM HoaDon
    WHERE TrangThai = N'?ã thanh toán'
        AND CAST(NgayTao AS DATE) BETWEEN @TuNgay AND @DenNgay
    GROUP BY CAST(NgayTao AS DATE)
    ORDER BY Ngay DESC;
END;
GO

-- Món bán ch?y nh?t
CREATE PROCEDURE SP_MonBanChay
    @Top INT = 10
AS
BEGIN
    SELECT TOP (@Top)
        ma.MaMonAn,
        ma.TenMonAn,
        dm.TenDanhMuc,
        SUM(ct.SoLuong) AS TongSoLuong,
        SUM(ct.ThanhTien) AS TongDoanhThu
    FROM ChiTietHoaDon ct
    INNER JOIN MonAn ma ON ct.MaMonAn = ma.MaMonAn
    INNER JOIN DanhMuc dm ON ma.MaDanhMuc = dm.MaDanhMuc
    INNER JOIN HoaDon h ON ct.MaHoaDon = h.MaHoaDon
    WHERE h.TrangThai = N'?ã thanh toán'
    GROUP BY ma.MaMonAn, ma.TenMonAn, dm.TenDanhMuc
    ORDER BY TongSoLuong DESC;
END;
GO

-- =============================================
-- VIEW
-- =============================================

-- View: Thông tin hóa ??n ??y ??
CREATE VIEW VW_HoaDonChiTiet
AS
SELECT 
    h.MaHoaDon,
    b.TenBan,
    h.NgayTao,
    kh.TenKhachHang,
    kh.SoDienThoai,
    ma.TenMonAn,
    ct.SoLuong,
    ct.DonGia,
    ct.ThanhTien AS ThanhTienMon,
    ct.GhiChu,
    h.TongTien,
    h.GiamGia,
    h.ThanhTien AS ThanhTienHoaDon,
    h.TrangThai,
    h.PhuongThucThanhToan
FROM HoaDon h
INNER JOIN Ban b ON h.MaBan = b.MaBan
LEFT JOIN KhachHang kh ON h.MaKhachHang = kh.MaKhachHang
INNER JOIN ChiTietHoaDon ct ON h.MaHoaDon = ct.MaHoaDon
INNER JOIN MonAn ma ON ct.MaMonAn = ma.MaMonAn;
GO

-- View: T?ng quan bàn
CREATE VIEW VW_TongQuanBan
AS
SELECT 
    b.MaBan,
    b.TenBan,
    b.SoChoNgoi,
    b.TrangThai,
    b.ViTri,
    b.GioVao,
    h.MaHoaDon,
    h.ThanhTien,
    DATEDIFF(MINUTE, b.GioVao, GETDATE()) AS SoPhutNgoi
FROM Ban b
LEFT JOIN HoaDon h ON b.MaBan = h.MaBan AND h.TrangThai = N'Ch?a thanh toán';
GO

PRINT N'========================================';
PRINT N'T?o database thành công!';
PRINT N'Database: QuanLyQuanAn';
PRINT N'S? b?ng: 7 (Users, DanhMuc, MonAn, Ban, KhachHang, HoaDon, ChiTietHoaDon)';
PRINT N'S? danh m?c: 5';
PRINT N'S? món ?n: 22';
PRINT N'S? bàn: 12';
PRINT N'S? users: 3';
PRINT N'========================================';
GO
