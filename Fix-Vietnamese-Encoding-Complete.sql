-- =====================================================
-- SUA LOI TIENG VIET TOAN BO DATABASE
-- =====================================================

USE QuanLyQuanAn;
GO

PRINT N'========================================';
PRINT N'SUA LOI TIENG VIET - TOAN BO DATABASE';
PRINT N'========================================';
PRINT N'';

-- 1. SUA MON AN
PRINT N'[1] Sua mon an...';

UPDATE MonAn SET TenMonAn = N'Bò Lúc L?c' WHERE MaMonAn = 10;
UPDATE MonAn SET TenMonAn = N'Bún Bò Hu?' WHERE MaMonAn = 7;
UPDATE MonAn SET TenMonAn = N'Bánh Flan' WHERE MaMonAn = 22;
UPDATE MonAn SET TenMonAn = N'Bánh Tr?ng Tr?n' WHERE MaMonAn = 13;
UPDATE MonAn SET TenMonAn = N'C?m Gà X?i M?' WHERE MaMonAn = 4;
UPDATE MonAn SET TenMonAn = N'C?m S??n Bì Ch?' WHERE MaMonAn = 5;
UPDATE MonAn SET TenMonAn = N'Chè Thái' WHERE MaMonAn = 20;
UPDATE MonAn SET TenMonAn = N'G?i Cu?n Tôm Th?t' WHERE MaMonAn = 1;
UPDATE MonAn SET TenMonAn = N'L?u Thái' WHERE MaMonAn = 9;
UPDATE MonAn SET TenMonAn = N'Mì Xào H?i S?n' WHERE MaMonAn = 8;
UPDATE MonAn SET TenMonAn = N'N??c Chanh T??i' WHERE MaMonAn = 18;
UPDATE MonAn SET TenMonAn = N'N??c Ng?t Coca' WHERE MaMonAn = 14;
UPDATE MonAn SET TenMonAn = N'Nem Rán' WHERE MaMonAn = 2;
UPDATE MonAn SET TenMonAn = N'Ph? Bò Tái' WHERE MaMonAn = 6;
UPDATE MonAn SET TenMonAn = N'Salad Tr?n' WHERE MaMonAn = 3;
UPDATE MonAn SET TenMonAn = N'Sinh T? B?' WHERE MaMonAn = 17;
UPDATE MonAn SET TenMonAn = N'Trà ?á' WHERE MaMonAn = 15;
UPDATE MonAn SET TenMonAn = N'Trà S?a Trân Châu' WHERE MaMonAn = 19;
UPDATE MonAn SET TenMonAn = N'Cà Phê S?a ?á' WHERE MaMonAn = 16;
UPDATE MonAn SET TenMonAn = N'Gà Rán' WHERE MaMonAn = 12;
UPDATE MonAn SET TenMonAn = N'Khoai Tây Chiên' WHERE MaMonAn = 11;
UPDATE MonAn SET TenMonAn = N'Kem Chocolate' WHERE MaMonAn = 21;

-- Sua mo ta mon an
UPDATE MonAn SET MoTa = N'1 ??a' WHERE MaMonAn = 10 AND MoTa LIKE '%??a%';
UPDATE MonAn SET MoTa = N'1 tô' WHERE MaMonAn = 7 AND MoTa LIKE '%t?%';
UPDATE MonAn SET MoTa = N'1 cái/ph?n' WHERE MaMonAn = 22 AND MoTa LIKE '%c?i/?c%';
UPDATE MonAn SET MoTa = N'1 ph?n' WHERE MaMonAn = 13 AND MoTa LIKE '%ph?n%';
UPDATE MonAn SET MoTa = N'1 ph?n c?m + gà' WHERE MaMonAn = 4 AND MoTa LIKE '%ph?n c?m%';
UPDATE MonAn SET MoTa = N'1 ph?n' WHERE MaMonAn = 5 AND MoTa LIKE '%ph?n%';
UPDATE MonAn SET MoTa = N'1 chén' WHERE MaMonAn = 20 AND MoTa LIKE '%ch?n%';
UPDATE MonAn SET MoTa = N'3 mi?ng' WHERE MaMonAn = 12 AND MoTa LIKE '%mi?ng%';
UPDATE MonAn SET MoTa = N'2 cu?n' WHERE MaMonAn = 1 AND MoTa LIKE '%cu?n%';
UPDATE MonAn SET MoTa = N'1 ly' WHERE MaMonAn IN (18, 21) AND MoTa LIKE '%ly%';
UPDATE MonAn SET MoTa = N'1 ph?n' WHERE MaMonAn = 11 AND MoTa LIKE '%ph?n%';
UPDATE MonAn SET MoTa = N'L?u 2-3 ng??i' WHERE MaMonAn = 9 AND MoTa LIKE '%L?u%';
UPDATE MonAn SET MoTa = N'1 ??a' WHERE MaMonAn = 8 AND MoTa LIKE '%??a%';
UPDATE MonAn SET MoTa = N'Lon 330ml' WHERE MaMonAn = 14;
UPDATE MonAn SET MoTa = N'5 cái/ph?n' WHERE MaMonAn = 2 AND MoTa LIKE '%c?i/?c%';
UPDATE MonAn SET MoTa = N'1 tô' WHERE MaMonAn = 6 AND MoTa LIKE '%t?%';
UPDATE MonAn SET MoTa = N'Salad rau c? t??i' WHERE MaMonAn = 3;
UPDATE MonAn SET MoTa = N'1 ly' WHERE MaMonAn IN (17, 19) AND MoTa LIKE '%ly%';

PRINT N'  - Da sua ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' mon an';

-- 2. SUA BAN
PRINT N'[2] Sua ban...';
UPDATE Ban SET TenBan = N'Bàn 01' WHERE MaBan = 1;
UPDATE Ban SET TenBan = N'Bàn 02' WHERE MaBan = 2;
UPDATE Ban SET TenBan = N'Bàn 03' WHERE MaBan = 3;
UPDATE Ban SET TenBan = N'Bàn 04' WHERE MaBan = 4;
UPDATE Ban SET TenBan = N'Bàn 05' WHERE MaBan = 5;
UPDATE Ban SET TenBan = N'Bàn 06' WHERE MaBan = 6;
UPDATE Ban SET TenBan = N'Bàn 07' WHERE MaBan = 7;
UPDATE Ban SET TenBan = N'Bàn 08' WHERE MaBan = 8;
UPDATE Ban SET TenBan = N'Bàn 09' WHERE MaBan = 9;
UPDATE Ban SET TenBan = N'Bàn 10' WHERE MaBan = 10;
UPDATE Ban SET TenBan = N'Bàn VIP 1' WHERE MaBan = 11;
UPDATE Ban SET TenBan = N'Bàn VIP 2' WHERE MaBan = 12;

UPDATE Ban SET ViTri = N'T?ng 1' WHERE MaBan BETWEEN 1 AND 5;
UPDATE Ban SET ViTri = N'T?ng 2' WHERE MaBan BETWEEN 6 AND 10;
UPDATE Ban SET ViTri = N'Phòng riêng' WHERE MaBan IN (11, 12);

UPDATE Ban SET TrangThai = N'Tr?ng' WHERE TrangThai NOT IN (N'Có khách', N'?ã ??t');
UPDATE Ban SET TrangThai = N'Có khách' WHERE TrangThai LIKE '%kh?ch%';
UPDATE Ban SET TrangThai = N'?ã ??t' WHERE TrangThai LIKE '%??t%';

PRINT N'  - Da sua ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' ban';

-- 3. SUA DANH MUC
PRINT N'[3] Sua danh muc...';
UPDATE DanhMuc SET TenDanhMuc = N'Món Chính' WHERE MaDanhMuc = 1;
UPDATE DanhMuc SET TenDanhMuc = N'Khai V?' WHERE MaDanhMuc = 2;
UPDATE DanhMuc SET TenDanhMuc = N'Tráng Mi?ng' WHERE MaDanhMuc = 3;
UPDATE DanhMuc SET TenDanhMuc = N'?? U?ng' WHERE MaDanhMuc = 4;
UPDATE DanhMuc SET TenDanhMuc = N'?n V?t' WHERE MaDanhMuc = 5;

PRINT N'  - Da sua ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' danh muc';

-- 4. SUA HOA DON (neu co)
PRINT N'[4] Sua hoa don...';
UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' WHERE TrangThai LIKE '%Ch?a%' OR TrangThai LIKE '%thanh to%n%';
UPDATE HoaDon SET TrangThai = N'?ã thanh toán' WHERE TrangThai LIKE '%?a thanh%' OR TrangThai LIKE '%paid%';
UPDATE HoaDon SET TrangThai = N'?ã h?y' WHERE TrangThai LIKE '%?a h%' OR TrangThai LIKE '%cancel%';
PRINT N'  - Da sua ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' hoa don';

-- 5. SUA USERS
PRINT N'[5] Sua users...';
UPDATE Users SET HoTen = N'Qu?n Tr? Viên' WHERE TaiKhoan = 'admin';
UPDATE Users SET HoTen = N'Nguy?n V?n Qu?n Lý' WHERE TaiKhoan = 'quanly';
UPDATE Users SET HoTen = N'Tr?n Th? Thu' WHERE TaiKhoan = 'nhanvien1';
UPDATE Users SET VaiTro = N'Admin' WHERE VaiTro LIKE '%dmin%' OR TaiKhoan = 'admin';
UPDATE Users SET VaiTro = N'QuanLy' WHERE VaiTro LIKE '%Quan%' OR VaiTro LIKE '%Manager%' OR TaiKhoan = 'quanly';
UPDATE Users SET VaiTro = N'NhanVien' WHERE VaiTro LIKE '%Nhan%' OR VaiTro LIKE '%Staff%' OR TaiKhoan LIKE 'nhanvien%';
PRINT N'  - Da sua ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' users';

-- 6. VERIFY
PRINT N'';
PRINT N'[6] Kiem tra ket qua...';
PRINT N'';

PRINT N'Mon an:';
SELECT MaMonAn, TenMonAn, MoTa, TrangThai FROM MonAn ORDER BY MaMonAn;

PRINT N'';
PRINT N'Ban:';
SELECT MaBan, TenBan, TrangThai, ViTri FROM Ban ORDER BY MaBan;

PRINT N'';
PRINT N'Danh muc:';
SELECT MaDanhMuc, TenDanhMuc FROM DanhMuc ORDER BY MaDanhMuc;

PRINT N'';
PRINT N'========================================';
PRINT N'HOAN THANH!';
PRINT N'========================================';
PRINT N'Da sua xong tat ca loi tieng Viet!';
PRINT N'Hay rebuild app va test lai.';
PRINT N'========================================';
GO
