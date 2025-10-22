-- =============================================
-- Script: T?o Database Qu?n L� Qu�n ?n
-- Version: 1.1 (Th�m b?ng User)
-- Date: 2024
-- =============================================

USE master;
GO

-- X�a database c? n?u t?n t?i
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
-- B?ng: Users (T�i kho?n ng??i d�ng)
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
-- B?ng: DanhMuc (Danh m?c m�n ?n)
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
-- B?ng: Ban (B�n ?n)
-- =============================================
CREATE TABLE Ban
(
    MaBan INT IDENTITY(1,1) PRIMARY KEY,
    TenBan NVARCHAR(50) NOT NULL,
    SoChoNgoi INT NOT NULL DEFAULT 4,
    TrangThai NVARCHAR(50) DEFAULT N'Trống',
    ViTri NVARCHAR(100) NULL,
    GioVao DATETIME NULL,
    CONSTRAINT UQ_Ban_TenBan UNIQUE(TenBan),
    CONSTRAINT CHK_Ban_SoChoNgoi CHECK (SoChoNgoi > 0),
    CONSTRAINT CHK_Ban_TrangThai CHECK (TrangThai IN (N'Trống', N'C� kh�ch', N'Đ� ??t'))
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
    TrangThai NVARCHAR(50) DEFAULT N'Ch?a thanh to�n',
    GhiChu NVARCHAR(500) NULL,
    PhuongThucThanhToan NVARCHAR(50) NULL,
    CONSTRAINT FK_HoaDon_Ban FOREIGN KEY (MaBan) REFERENCES Ban(MaBan),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    CONSTRAINT CHK_HoaDon_TongTien CHECK (TongTien >= 0),
    CONSTRAINT CHK_HoaDon_GiamGia CHECK (GiamGia >= 0),
    CONSTRAINT CHK_HoaDon_ThanhTien CHECK (ThanhTien >= 0),
    CONSTRAINT CHK_HoaDon_TrangThai CHECK (TrangThai IN (N'Ch?a thanh to�n', N'Đ� thanh to�n', N'Đ� h?y'))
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
-- TRIGGER: T? ??ng t�nh ThanhTien trong ChiTietHoaDon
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
-- TRIGGER: C?p nh?t TongTien v� ThanhTien c?a HoaDon khi thay ??i ChiTietHoaDon
-- =============================================
CREATE TRIGGER TRG_ChiTietHoaDon_CapNhatHoaDon
ON ChiTietHoaDon
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    -- C?p nh?t h�a ??n t? c�c chi ti?t m?i th�m/s?a
    IF EXISTS (SELECT * FROM inserted)
    BEGIN
        UPDATE HoaDon
        SET TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = HoaDon.MaHoaDon),
            ThanhTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = HoaDon.MaHoaDon) - GiamGia
        WHERE MaHoaDon IN (SELECT DISTINCT MaHoaDon FROM inserted);
    END

    -- C?p nh?t h�a ??n t? c�c chi ti?t b? x�a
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

-- Users m?u (m?t kh?u: admin v� user123)
INSERT INTO Users (TaiKhoan, MatKhau, HoTen, Email, VaiTro, TrangThai) VALUES
(N'admin', N'admin', N'Qu?n Tr? Vi�n', N'admin@quanan.com', N'Admin', 1),
(N'quanly', N'quanly123', N'Nguy?n V?n Qu?n L�', N'quanly@quanan.com', N'QuanLy', 1),
(N'nhanvien1', N'nhanvien123', N'Tr?n Th? Thu', N'nhanvien1@quanan.com', N'NhanVien', 1);
GO

-- Danh m?c m�n ?n
INSERT INTO DanhMuc (TenDanhMuc, MauSac, MoTa) VALUES
(N'Khai V?', '#FF6B6B', N'C�c m�n ?n khai v?, appetizer'),
(N'M�n Ch�nh', '#4ECDC4', N'M�n ch�nh, m�n m?n'),
(N'Đn V?t', '#FFE66D', N'M�n ?n v?t, snack'),
(N'Đ? U?ng', '#95E1D3', N'N??c u?ng, ?? u?ng'),
(N'Tr�ng Mi?ng', '#F38181', N'M�n tr�ng mi?ng, dessert');
GO

-- M�n ?n
INSERT INTO MonAn (TenMonAn, MaDanhMuc, DonGia, MoTa, TrangThai) VALUES
-- Khai v?
(N'G?i Cu?n T�m Th?t', 1, 25000, N'2 cu?n', N'Còn'),
(N'Nem R�n', 1, 30000, N'5 chi?c', N'Còn'),
(N'Salad Tr?n', 1, 35000, N'Salad rau c? t??i', N'Còn'),

-- M�n ch�nh
(N'C?m G� X?i M?', 2, 45000, N'1 ph?n c?m + g�', N'Còn'),
(N'C?m S??n B� Ch?', 2, 50000, N'1 ph?n', N'Còn'),
(N'Ph? B� T�i', 2, 55000, N'1 t�', N'Còn'),
(N'B�n B� Hu?', 2, 50000, N'1 t�', N'Còn'),
(N'M� X�o H?i S?n', 2, 60000, N'1 ??a', N'Còn'),
(N'L?u Th�i', 2, 200000, N'L?u 2-3 ng??i', N'Còn'),
(N'B� L�c L?c', 2, 120000, N'1 ??a', N'Còn'),

-- ?n v?t
(N'Khoai T�y Chi�n', 3, 25000, N'1 ph?n', N'Còn'),
(N'G� R�n', 3, 35000, N'3 mi?ng', N'Còn'),
(N'B�nh Tr�ng Tr?n', 3, 20000, N'1 ph?n', N'Còn'),

-- ?? u?ng
(N'N??c Ng?t Coca', 4, 15000, N'Lon 330ml', N'Còn'),
(N'Tr� ?�', 4, 5000, N'1 ly', N'Còn'),
(N'C� Ph� S?a ?�', 4, 20000, N'1 ly', N'Còn'),
(N'Sinh T? B?', 4, 30000, N'1 ly', N'Còn'),
(N'N??c Chanh T??i', 4, 15000, N'1 ly', N'Còn'),
(N'Tr� S?a Tr�n Ch�u', 4, 25000, N'1 ly', N'Còn'),

-- Tr�ng mi?ng
(N'Ch� Th�i', 5, 20000, N'1 ch�n', N'Còn'),
(N'Kem Chocolate', 5, 25000, N'1 ly', N'Còn'),
(N'B�nh Flan', 5, 15000, N'1 chi?c', N'Còn');
GO

-- B�n ?n
INSERT INTO Ban (TenBan, SoChoNgoi, TrangThai, ViTri) VALUES
(N'B�n 01', 4, N'Trống', N'T?ng 1'),
(N'B�n 02', 4, N'Trống', N'T?ng 1'),
(N'B�n 03', 6, N'Trống', N'T?ng 1'),
(N'B�n 04', 4, N'Trống', N'T?ng 1'),
(N'B�n 05', 2, N'Trống', N'T?ng 1'),
(N'B�n 06', 4, N'Trống', N'T?ng 2'),
(N'B�n 07', 4, N'Trống', N'T?ng 2'),
(N'B�n 08', 6, N'Trống', N'T?ng 2'),
(N'B�n 09', 8, N'Trống', N'T?ng 2'),
(N'B�n 10', 4, N'Trống', N'T?ng 2'),
(N'B�n VIP 1', 10, N'Trống', N'Ph�ng ri�ng'),
(N'B�n VIP 2', 12, N'Trống', N'Ph�ng ri�ng');
GO

-- Kh�ch h�ng m?u
INSERT INTO KhachHang (TenKhachHang, SoDienThoai, Email, DiaChi, DiemTichLuy) VALUES
(N'Nguy?n V?n A', '0901234567', 'vana@email.com', N'123 ???ng ABC, Q1, TP.HCM', 100),
(N'Tr?n Th? B', '0912345678', 'thib@email.com', N'456 ???ng XYZ, Q2, TP.HCM', 50),
(N'L� V?n C', '0923456789', 'vanc@email.com', N'789 ???ng DEF, Q3, TP.HCM', 200);
GO

-- H�a ??n m?u (?� thanh to�n)
INSERT INTO HoaDon (MaBan, MaKhachHang, NgayTao, TongTien, GiamGia, ThanhTien, TrangThai, PhuongThucThanhToan) VALUES
(1, 1, DATEADD(DAY, -1, GETDATE()), 0, 0, 0, N'Đ� thanh to�n', N'Ti?n m?t'),
(2, 2, DATEADD(DAY, -2, GETDATE()), 0, 0, 0, N'Đ� thanh to�n', N'Chuy?n kho?n');
GO

-- Chi ti?t h�a ??n m?u
INSERT INTO ChiTietHoaDon (MaHoaDon, MaMonAn, SoLuong, DonGia, ThanhTien, ThoiGianGoi) VALUES
-- H�a ??n 1
(1, 4, 2, 45000, 90000, DATEADD(DAY, -1, GETDATE())),
(1, 16, 2, 20000, 40000, DATEADD(DAY, -1, GETDATE())),
(1, 14, 2, 15000, 30000, DATEADD(DAY, -1, GETDATE())),

-- H�a ??n 2
(2, 6, 1, 55000, 55000, DATEADD(DAY, -2, GETDATE())),
(2, 17, 1, 30000, 30000, DATEADD(DAY, -2, GETDATE())),
(2, 20, 1, 20000, 20000, DATEADD(DAY, -2, GETDATE()));
GO

-- =============================================
-- STORED PROCEDURES
-- =============================================

-- L?y th�ng tin b�n v� h�a ??n ch?a thanh to�n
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
    LEFT JOIN HoaDon h ON b.MaBan = h.MaBan AND h.TrangThai = N'Ch?a thanh to�n'
    ORDER BY b.MaBan;
END;
GO

-- B�o c�o doanh thu theo ng�y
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
    WHERE TrangThai = N'Đ� thanh to�n'
        AND CAST(NgayTao AS DATE) BETWEEN @TuNgay AND @DenNgay
    GROUP BY CAST(NgayTao AS DATE)
    ORDER BY Ngay DESC;
END;
GO

-- M�n b�n ch?y nh?t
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
    WHERE h.TrangThai = N'Đ� thanh to�n'
    GROUP BY ma.MaMonAn, ma.TenMonAn, dm.TenDanhMuc
    ORDER BY TongSoLuong DESC;
END;
GO

-- =============================================
-- VIEW
-- =============================================

-- View: Th�ng tin h�a ??n ??y ??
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

-- View: T?ng quan b�n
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
LEFT JOIN HoaDon h ON b.MaBan = h.MaBan AND h.TrangThai = N'Ch?a thanh to�n';
GO

PRINT N'========================================';
PRINT N'T?o database th�nh c�ng!';
PRINT N'Database: QuanLyQuanAn';
PRINT N'S? b?ng: 7 (Users, DanhMuc, MonAn, Ban, KhachHang, HoaDon, ChiTietHoaDon)';
PRINT N'S? danh m?c: 5';
PRINT N'S? m�n ?n: 22';
PRINT N'S? b�n: 12';
PRINT N'S? users: 3';
PRINT N'========================================';
GO

