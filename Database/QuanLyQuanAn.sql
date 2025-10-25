-- =============================================
-- DATABASE QUẢN LÝ QUÁN ĂN - COMPLETE SETUP
-- =============================================
-- Script này tạo database, bảng, dữ liệu mẫu, triggers, và cấp quyền
-- Chạy toàn bộ script một lần để setup hoàn chỉnh
-- =============================================

USE master;
GO

-- Xóa database cũ nếu tồn tại
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'QuanLyQuanAn')
BEGIN
    ALTER DATABASE QuanLyQuanAn SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyQuanAn;
END
GO

-- Tạo database mới
CREATE DATABASE QuanLyQuanAn;
GO

USE QuanLyQuanAn;
GO

-- =============================================
-- PART 1: TẠO CÁC BẢNG
-- =============================================

-- Bảng: Users (Tài khoản người dùng)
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

-- Bảng: DanhMuc (Danh mục món ăn)
CREATE TABLE DanhMuc
(
    MaDanhMuc INT PRIMARY KEY IDENTITY(1,1),
    TenDanhMuc NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500),
    MauSac VARCHAR(20),
    CONSTRAINT UQ_DanhMuc_TenDanhMuc UNIQUE(TenDanhMuc)
);
GO

-- Bảng: MonAn
CREATE TABLE MonAn
(
    MaMonAn INT PRIMARY KEY IDENTITY(1,1),
    TenMonAn NVARCHAR(200) NOT NULL,
    MaDanhMuc INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL DEFAULT 0,
    HinhAnh NVARCHAR(500),
    MoTa NVARCHAR(1000),
    TrangThai NVARCHAR(50) DEFAULT N'Còn',
    FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc),
    CONSTRAINT CHK_MonAn_DonGia CHECK (DonGia >= 0),
    CONSTRAINT CHK_MonAn_TrangThai CHECK (TrangThai IN (N'Còn', N'Hết'))
);
GO

-- Bảng: Ban (Bàn ăn)
CREATE TABLE Ban
(
    MaBan INT PRIMARY KEY IDENTITY(1,1),
    TenBan NVARCHAR(50) NOT NULL,
    SoChoNgoi INT NOT NULL DEFAULT 4,
    TrangThai NVARCHAR(50) DEFAULT N'Trống',
    ViTri NVARCHAR(100),
    GioVao DATETIME NULL,
    CONSTRAINT UQ_Ban_TenBan UNIQUE(TenBan),
    CONSTRAINT CHK_Ban_SoChoNgoi CHECK (SoChoNgoi > 0),
    CONSTRAINT CHK_Ban_TrangThai CHECK (TrangThai IN (N'Trống', N'Có khách', N'Đã đặt'))
);
GO

-- Bảng: KhachHang (Hệ thống tích điểm)
CREATE TABLE KhachHang
(
    MaKhachHang INT PRIMARY KEY IDENTITY(1,1),
    TenKhachHang NVARCHAR(200) NOT NULL,
    SoDienThoai VARCHAR(20) NOT NULL UNIQUE,
    Email NVARCHAR(200),
    DiemTichLuy INT DEFAULT 0,
    LoaiThanhVien NVARCHAR(50) DEFAULT N'Đồng',
    NgayDangKy DATETIME DEFAULT GETDATE(),
    NgaySinhNhat DATE NULL,
    GhiChu NVARCHAR(500),
    CONSTRAINT CHK_KhachHang_LoaiThanhVien CHECK (LoaiThanhVien IN (N'Đồng', N'Bạc', N'Vàng', N'Kim Cương'))
);
GO

-- Bảng: HoaDon
CREATE TABLE HoaDon
(
    MaHoaDon INT PRIMARY KEY IDENTITY(1,1),
  MaBan INT NOT NULL,
    MaKhachHang INT NULL,
    NgayTao DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,2) DEFAULT 0,
    GiamGia DECIMAL(18,2) DEFAULT 0,
    ThanhTien DECIMAL(18,2) DEFAULT 0,
    TrangThai NVARCHAR(50) DEFAULT N'Chưa thanh toán',
    GhiChu NVARCHAR(500),
    PhuongThucThanhToan NVARCHAR(50),
    DiemSuDung INT DEFAULT 0,
    DiemTichLuy INT DEFAULT 0,
    FOREIGN KEY (MaBan) REFERENCES Ban(MaBan),
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    CONSTRAINT CHK_HoaDon_TongTien CHECK (TongTien >= 0),
  CONSTRAINT CHK_HoaDon_GiamGia CHECK (GiamGia >= 0),
    CONSTRAINT CHK_HoaDon_ThanhTien CHECK (ThanhTien >= 0),
    CONSTRAINT CHK_HoaDon_TrangThai CHECK (TrangThai IN (N'Chưa thanh toán', N'Đã thanh toán', N'Đã hủy'))
);
GO

-- Bảng: ChiTietHoaDon
CREATE TABLE ChiTietHoaDon
(
    MaChiTiet INT PRIMARY KEY IDENTITY(1,1),
    MaHoaDon INT NOT NULL,
    MaMonAn INT NOT NULL,
    SoLuong INT NOT NULL DEFAULT 1,
    DonGia DECIMAL(18,2) NOT NULL,
    ThanhTien DECIMAL(18,2) NOT NULL,
    GhiChu NVARCHAR(500),
    ThoiGianGoi DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon) ON DELETE CASCADE,
    FOREIGN KEY (MaMonAn) REFERENCES MonAn(MaMonAn),
    CONSTRAINT CHK_ChiTietHoaDon_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CHK_ChiTietHoaDon_DonGia CHECK (DonGia >= 0),
 CONSTRAINT CHK_ChiTietHoaDon_ThanhTien CHECK (ThanhTien >= 0)
);
GO

-- Bảng: LichSuDiem (Lịch sử tích lũy điểm)
CREATE TABLE LichSuDiem
(
    MaLichSu INT PRIMARY KEY IDENTITY(1,1),
    MaKhachHang INT NOT NULL,
    MaHoaDon INT NULL,
    LoaiGiaoDich NVARCHAR(50) NOT NULL,
    DiemThayDoi INT NOT NULL,
    DiemTruoc INT NOT NULL,
    DiemSau INT NOT NULL,
    NgayGiaoDich DATETIME DEFAULT GETDATE(),
    GhiChu NVARCHAR(500),
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon)
);
GO

PRINT N'✅ [PART 1] Tạo 7 bảng thành công';
GO

-- =============================================
-- PART 2: TẠO TRIGGERS
-- =============================================

-- Trigger: Tính ThanhTien của ChiTietHoaDon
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

-- Trigger: Cập nhật TongTien của HoaDon
CREATE TRIGGER TRG_ChiTietHoaDon_CapNhatHoaDon
ON ChiTietHoaDon
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    IF EXISTS (SELECT * FROM inserted)
    BEGIN
UPDATE HoaDon
        SET TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = HoaDon.MaHoaDon),
       ThanhTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = HoaDon.MaHoaDon) - GiamGia
     WHERE MaHoaDon IN (SELECT DISTINCT MaHoaDon FROM inserted);
    END

  IF EXISTS (SELECT * FROM deleted)
    BEGIN
        UPDATE HoaDon
        SET TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = HoaDon.MaHoaDon),
        ThanhTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietHoaDon WHERE MaHoaDon = HoaDon.MaHoaDon) - GiamGia
      WHERE MaHoaDon IN (SELECT DISTINCT MaHoaDon FROM deleted);
    END
END;
GO

-- Trigger: Cập nhật ThanhTien khi thay đổi GiamGia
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

PRINT N'✅ [PART 2] Tạo 3 triggers thành công';
GO

-- =============================================
-- PART 3: INSERT DỮ LIỆU MẪU
-- =============================================

-- Danh mục
INSERT INTO DanhMuc (TenDanhMuc, MoTa, MauSac) VALUES
(N'Khai vị', N'Các món khai vị', '#64B464'),
(N'Món chính', N'Các món ăn chính', '#4682B4'),
(N'Ăn vặt', N'Đồ ăn vặt', '#FF8C64'),
(N'Đồ uống', N'Nước uống các loại', '#FFB432');
GO

-- Món ăn
INSERT INTO MonAn (TenMonAn, MaDanhMuc, DonGia, TrangThai) VALUES
(N'Gỏi cuốn', 1, 25000, N'Còn'),
(N'Nem rán', 1, 30000, N'Còn'),
(N'Salad', 1, 35000, N'Còn'),
(N'Gỏi ngó sen', 1, 40000, N'Còn'),
(N'Cơm chiên', 2, 45000, N'Còn'),
(N'Mì xào', 2, 50000, N'Còn'),
(N'Phở bò', 2, 55000, N'Còn'),
(N'Bánh mì', 2, 25000, N'Còn'),
(N'Bánh ngọt', 3, 30000, N'Còn'),
(N'Kem đá bào', 3, 35000, N'Còn'),
(N'Trà - Cà phê', 4, 25000, N'Còn'),
(N'Bia', 4, 20000, N'Còn'),
(N'Nước ngọt', 4, 15000, N'Còn'),
(N'Bánh bao sườn', 3, 20000, N'Còn'),
(N'Sinh tố', 4, 30000, N'Còn'),
(N'Nước suối', 4, 10000, N'Còn');
GO

-- Bàn ăn
INSERT INTO Ban (TenBan, SoChoNgoi, TrangThai, ViTri) VALUES
(N'Bàn 01', 4, N'Trống', N'Tầng 1 - Khu A'),
(N'Bàn 02', 4, N'Trống', N'Tầng 1 - Khu A'),
(N'Bàn 03', 6, N'Trống', N'Tầng 1 - Khu A'),
(N'Bàn 04', 4, N'Trống', N'Tầng 1 - Khu B'),
(N'Bàn 05', 4, N'Trống', N'Tầng 1 - Khu B'),
(N'Bàn 06', 8, N'Trống', N'Tầng 1 - Khu B'),
(N'Bàn 07', 4, N'Trống', N'Tầng 2 - Khu C'),
(N'Bàn 08', 4, N'Trống', N'Tầng 2 - Khu C'),
(N'Bàn 09', 6, N'Trống', N'Tầng 2 - Khu C'),
(N'Bàn 10', 4, N'Trống', N'Tầng 2 - Khu D');
GO

-- Khách hàng mẫu
INSERT INTO KhachHang (TenKhachHang, SoDienThoai, Email, DiemTichLuy, LoaiThanhVien, NgaySinhNhat) VALUES
(N'Nguyễn Văn A', '0901234567', 'nguyenvana@email.com', 250, N'Bạc', '1990-05-15'),
(N'Trần Thị B', '0912345678', 'tranthib@email.com', 550, N'Vàng', '1985-08-20'),
(N'Lê Văn C', '0923456789', 'levanc@email.com', 1200, N'Kim Cương', '1992-12-10'),
(N'Phạm Thị D', '0934567890', 'phamthid@email.com', 80, N'Đồng', '1995-03-25');
GO

-- Users mẫu
INSERT INTO Users (TaiKhoan, MatKhau, HoTen, Email, VaiTro) VALUES
(N'admin', N'admin', N'Quản Trị Viên', N'admin@quanan.com', N'Admin'),
(N'quanly', N'quanly123', N'Nguyễn Văn Quản Lý', N'quanly@quanan.com', N'QuanLy'),
(N'nhanvien1', N'nhanvien123', N'Trần Thị Thu', N'nhanvien1@quanan.com', N'NhanVien');
GO

PRINT N'✅ [PART 3] Insert dữ liệu mẫu thành công';
PRINT N'   - 4 danh mục';
PRINT N'   - 16 món ăn';
PRINT N'   - 10 bàn';
PRINT N' - 4 khách hàng';
PRINT N'   - 3 users';
GO

-- =============================================
-- PART 4: CẤP QUYỀN TRUY CẬP
-- =============================================

USE master
GO

-- Option 1: Windows Authentication
PRINT N'[PART 4] CẤP QUYỀN...';

-- Thay 'PC-HACKERSIKE\hackersike123' bằng tên Windows user của bạn
-- Hoặc bỏ qua phần này nếu dùng SQL Authentication
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'PC-HACKERSIKE\hackersike123')
BEGIN
    CREATE LOGIN [PC-HACKERSIKE\hackersike123] FROM WINDOWS
END
GO

USE QuanLyQuanAn
GO

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'PC-HACKERSIKE\hackersike123')
BEGIN
    CREATE USER [PC-HACKERSIKE\hackersike123] FOR LOGIN [PC-HACKERSIKE\hackersike123]
    ALTER ROLE db_owner ADD MEMBER [PC-HACKERSIKE\hackersike123]
END
GO

-- Option 2: SQL Server Authentication
USE master
GO

IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'QuanAnUser')
BEGIN
    CREATE LOGIN QuanAnUser WITH PASSWORD = '123456', CHECK_POLICY = OFF
END
GO

USE QuanLyQuanAn
GO

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'QuanAnUser')
BEGIN
    CREATE USER QuanAnUser FOR LOGIN QuanAnUser
    ALTER ROLE db_owner ADD MEMBER QuanAnUser
END
GO

PRINT N'✅ [PART 4] Cấp quyền thành công';
GO

-- =============================================
-- VERIFICATION
-- =============================================

PRINT N'';
PRINT N'========== SETUP HOÀN TẤT ==========';
PRINT N'Database: QuanLyQuanAn';
PRINT N'';
PRINT N'📊 Các bảng tạo được:';
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

PRINT N'';
PRINT N'📋 Thông tin dữ liệu:';
SELECT 'Ban' as [Object], COUNT(*) as [Count] FROM Ban
UNION ALL
SELECT 'DanhMuc', COUNT(*) FROM DanhMuc
UNION ALL
SELECT 'MonAn', COUNT(*) FROM MonAn
UNION ALL
SELECT 'KhachHang', COUNT(*) FROM KhachHang
UNION ALL
SELECT 'Users', COUNT(*) FROM Users
UNION ALL
SELECT 'HoaDon', COUNT(*) FROM HoaDon
UNION ALL
SELECT 'ChiTietHoaDon', COUNT(*) FROM ChiTietHoaDon
ORDER BY [Object];
GO

PRINT N'';
PRINT N'🔗 Connection Strings:';
PRINT N'';
PRINT N'1. Windows Authentication:';
PRINT N'   Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;Trusted_Connection=true;';
PRINT N'';
PRINT N'2. SQL Server Authentication:';
PRINT N'   Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;User Id=QuanAnUser;Password=123456;';
PRINT N'';
PRINT N'⚠️ IMPORTANT: Change password 123456 to a secure password!';
PRINT N'';
PRINT N'=====================================';
GO
