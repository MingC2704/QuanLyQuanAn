-- ================================================
-- TẠO DATABASE QUẢN LÝ QUÁN ĂN
-- ================================================

USE master;
GO

-- Xóa database nếu đã tồn tại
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

-- ================================================
-- BẢNG DANH MỤC MÓN ĂN
-- ================================================
CREATE TABLE DanhMuc (
    MaDanhMuc INT PRIMARY KEY IDENTITY(1,1),
    TenDanhMuc NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500),
    MauSac VARCHAR(20) -- Mã màu để hiển thị
);
GO

-- ================================================
-- BẢNG MÓN ĂN
-- ================================================
CREATE TABLE MonAn (
    MaMonAn INT PRIMARY KEY IDENTITY(1,1),
    TenMonAn NVARCHAR(200) NOT NULL,
    MaDanhMuc INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL DEFAULT 0,
    HinhAnh NVARCHAR(500),
    MoTa NVARCHAR(1000),
    TrangThai NVARCHAR(50) DEFAULT N'Còn', -- Còn, Hết
    FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc)
);
GO

-- ================================================
-- BẢNG BÀN
-- ================================================
CREATE TABLE Ban (
    MaBan INT PRIMARY KEY IDENTITY(1,1),
    TenBan NVARCHAR(50) NOT NULL,
    SoChoNgoi INT NOT NULL DEFAULT 4,
    TrangThai NVARCHAR(50) DEFAULT N'Trống', -- Trống, Có khách, Đã đặt
    ViTri NVARCHAR(100),
    GioVao DATETIME NULL
);
GO

-- ================================================
-- BẢNG KHÁCH HÀNG (TÍC ĐIỂM)
-- ================================================
CREATE TABLE KhachHang (
    MaKhachHang INT PRIMARY KEY IDENTITY(1,1),
    TenKhachHang NVARCHAR(200) NOT NULL,
    SoDienThoai VARCHAR(20) NOT NULL UNIQUE,
    Email NVARCHAR(200),
    DiemTichLuy INT DEFAULT 0,
    LoaiThanhVien NVARCHAR(50) DEFAULT N'Đồng', -- Đồng, Bạc, Vàng, Kim Cương
    NgayDangKy DATETIME DEFAULT GETDATE(),
    NgaySinhNhat DATE NULL,
    GhiChu NVARCHAR(500)
);
GO

-- ================================================
-- BẢNG HÓA ĐƠN
-- ================================================
CREATE TABLE HoaDon (
    MaHoaDon INT PRIMARY KEY IDENTITY(1,1),
    MaBan INT NOT NULL,
    MaKhachHang INT NULL, -- Thêm liên kết với khách hàng
    NgayTao DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,2) DEFAULT 0,
    GiamGia DECIMAL(18,2) DEFAULT 0,
    ThanhTien DECIMAL(18,2) DEFAULT 0,
    TrangThai NVARCHAR(50) DEFAULT N'Chưa thanh toán',
    GhiChu NVARCHAR(500),
    PhuongThucThanhToan NVARCHAR(50),
    DiemSuDung INT DEFAULT 0, -- Điểm khách hàng đã sử dụng
    DiemTichLuy INT DEFAULT 0, -- Điểm tích lũy từ hóa đơn này
    FOREIGN KEY (MaBan) REFERENCES Ban(MaBan),
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang)
);
GO

-- ================================================
-- BẢNG CHI TIẾT HÓA ĐƠN
-- ================================================
CREATE TABLE ChiTietHoaDon (
    MaChiTiet INT PRIMARY KEY IDENTITY(1,1),
    MaHoaDon INT NOT NULL,
    MaMonAn INT NOT NULL,
    SoLuong INT NOT NULL DEFAULT 1,
    DonGia DECIMAL(18,2) NOT NULL,
    ThanhTien DECIMAL(18,2) NOT NULL,
    GhiChu NVARCHAR(500),
    ThoiGianGoi DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon) ON DELETE CASCADE,
    FOREIGN KEY (MaMonAn) REFERENCES MonAn(MaMonAn)
);
GO

-- ================================================
-- BẢNG LỊCH SỬ ĐIỂM (Tracking điểm tích lũy)
-- ================================================
CREATE TABLE LichSuDiem (
    MaLichSu INT PRIMARY KEY IDENTITY(1,1),
    MaKhachHang INT NOT NULL,
    MaHoaDon INT NULL,
    LoaiGiaoDich NVARCHAR(50) NOT NULL, -- Tích điểm, Sử dụng, Điều chỉnh
    DiemThayDoi INT NOT NULL, -- Số điểm thay đổi (+/-)
    DiemTruoc INT NOT NULL,
    DiemSau INT NOT NULL,
    NgayGiaoDich DATETIME DEFAULT GETDATE(),
    GhiChu NVARCHAR(500),
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon)
);
GO

-- ================================================
-- INSERT DỮ LIỆU MẪU
-- ================================================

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

-- Bàn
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

PRINT N'✅ Tạo database thành công!';
PRINT N'📊 Đã thêm:';
PRINT N'   - 4 Danh mục món ăn';
PRINT N'   - 16 Món ăn';
PRINT N'   - 10 Bàn';
PRINT N'   - 4 Khách hàng mẫu';
PRINT N'   - Hệ thống tích điểm hoàn chỉnh';
GO
