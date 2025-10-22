-- =====================================================
-- SCRIPT SUA LOI ENCODING VA CONSTRAINT TRONG DATABASE
-- =====================================================

USE QuanLyQuanAn;
GO

PRINT N'========================================';
PRINT N'KIEM TRA VA SUA LOI ENCODING';
PRINT N'========================================';
GO

-- 1. Kiem tra encoding cua cac bang
PRINT N'';
PRINT N'[1] Kiem tra collation hien tai:';
SELECT 
    TABLE_NAME, 
    COLUMN_NAME, 
    DATA_TYPE,
    COLLATION_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN ('HoaDon', 'Ban', 'MonAn', 'DanhMuc', 'Users')
AND DATA_TYPE IN ('nvarchar', 'varchar', 'nchar', 'char');
GO

-- 2. Xoa constraints cu neu can
PRINT N'';
PRINT N'[2] Xoa va tao lai constraints:';

-- Drop old constraints
IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_HoaDon_TrangThai')
BEGIN
    ALTER TABLE HoaDon DROP CONSTRAINT CHK_HoaDon_TrangThai;
    PRINT N'  - Da xoa constraint CHK_HoaDon_TrangThai';
END

IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_Ban_TrangThai')
BEGIN
    ALTER TABLE Ban DROP CONSTRAINT CHK_Ban_TrangThai;
    PRINT N'  - Da xoa constraint CHK_Ban_TrangThai';
END

IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_MonAn_TrangThai')
BEGIN
    ALTER TABLE MonAn DROP CONSTRAINT CHK_MonAn_TrangThai;
    PRINT N'  - Da xoa constraint CHK_MonAn_TrangThai';
END

IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_Users_VaiTro')
BEGIN
    ALTER TABLE Users DROP CONSTRAINT CHK_Users_VaiTro;
    PRINT N'  - Da xoa constraint CHK_Users_VaiTro';
END
GO

-- 3. Tao lai constraints voi prefix N'
PRINT N'';
PRINT N'[3] Tao lai constraints voi encoding dung:';

ALTER TABLE HoaDon 
ADD CONSTRAINT CHK_HoaDon_TrangThai 
CHECK (TrangThai IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y'));
PRINT N'  - Da tao constraint CHK_HoaDon_TrangThai';

ALTER TABLE Ban 
ADD CONSTRAINT CHK_Ban_TrangThai 
CHECK (TrangThai IN (N'Tr?ng', N'Có khách', N'?ã ??t'));
PRINT N'  - Da tao constraint CHK_Ban_TrangThai';

ALTER TABLE MonAn 
ADD CONSTRAINT CHK_MonAn_TrangThai 
CHECK (TrangThai IN (N'Còn', N'H?t'));
PRINT N'  - Da tao constraint CHK_MonAn_TrangThai';

ALTER TABLE Users 
ADD CONSTRAINT CHK_Users_VaiTro 
CHECK (VaiTro IN (N'Admin', N'QuanLy', N'NhanVien'));
PRINT N'  - Da tao constraint CHK_Users_VaiTro';
GO

-- 4. Cap nhat du lieu hien co de dam bao encoding dung
PRINT N'';
PRINT N'[4] Cap nhat du lieu hien tai:';

-- Update HoaDon
UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' WHERE TrangThai = 'Ch?a thanh toán' OR TrangThai LIKE '%?%';
UPDATE HoaDon SET TrangThai = N'?ã thanh toán' WHERE TrangThai = '?ã thanh toán' OR TrangThai LIKE '%?%';
UPDATE HoaDon SET TrangThai = N'?ã h?y' WHERE TrangThai = '?ã h?y' OR TrangThai LIKE '%?%';
PRINT N'  - Da cap nhat HoaDon.TrangThai';

-- Update Ban
UPDATE Ban SET TrangThai = N'Tr?ng' WHERE TrangThai = 'Tr?ng' OR TrangThai LIKE '%?%';
UPDATE Ban SET TrangThai = N'Có khách' WHERE TrangThai = 'Có khách' OR TrangThai LIKE '%?%';
UPDATE Ban SET TrangThai = N'?ã ??t' WHERE TrangThai = '?ã ??t' OR TrangThai LIKE '%?%';
PRINT N'  - Da cap nhat Ban.TrangThai';

-- Update MonAn
UPDATE MonAn SET TrangThai = N'Còn' WHERE TrangThai = 'Còn' OR TrangThai LIKE '%?%';
UPDATE MonAn SET TrangThai = N'H?t' WHERE TrangThai = 'H?t' OR TrangThai LIKE '%?%';
PRINT N'  - Da cap nhat MonAn.TrangThai';

-- Update Users
UPDATE Users SET VaiTro = N'Admin' WHERE VaiTro = 'Admin' OR VaiTro LIKE '%?%';
UPDATE Users SET VaiTro = N'QuanLy' WHERE VaiTro = 'QuanLy' OR VaiTro LIKE '%?%';
UPDATE Users SET VaiTro = N'NhanVien' WHERE VaiTro = 'NhanVien' OR VaiTro LIKE '%?%';
PRINT N'  - Da cap nhat Users.VaiTro';
GO

-- 5. Kiem tra ket qua
PRINT N'';
PRINT N'[5] Kiem tra du lieu sau khi sua:';

PRINT N'';
PRINT N'HoaDon.TrangThai:';
SELECT DISTINCT TrangThai, COUNT(*) AS SoLuong 
FROM HoaDon 
GROUP BY TrangThai;

PRINT N'';
PRINT N'Ban.TrangThai:';
SELECT DISTINCT TrangThai, COUNT(*) AS SoLuong 
FROM Ban 
GROUP BY TrangThai;

PRINT N'';
PRINT N'MonAn.TrangThai:';
SELECT DISTINCT TrangThai, COUNT(*) AS SoLuong 
FROM MonAn 
GROUP BY TrangThai;

PRINT N'';
PRINT N'Users.VaiTro:';
SELECT DISTINCT VaiTro, COUNT(*) AS SoLuong 
FROM Users 
GROUP BY VaiTro;
GO

-- 6. Test insert moi
PRINT N'';
PRINT N'[6] Test insert du lieu moi:';

BEGIN TRY
    -- Test insert HoaDon
    DECLARE @TestMaBan INT = (SELECT TOP 1 MaBan FROM Ban WHERE TrangThai = N'Tr?ng');
    
    IF @TestMaBan IS NOT NULL
    BEGIN
        INSERT INTO HoaDon (MaBan, NgayTao, TongTien, GiamGia, ThanhTien, TrangThai)
        VALUES (@TestMaBan, GETDATE(), 0, 0, 0, N'Ch?a thanh toán');
        
        DECLARE @TestMaHoaDon INT = SCOPE_IDENTITY();
        
        DELETE FROM HoaDon WHERE MaHoaDon = @TestMaHoaDon;
        
        PRINT N'  [OK] Test insert HoaDon thanh cong!';
    END
    ELSE
    BEGIN
        PRINT N'  [INFO] Khong co ban trong de test';
    END
END TRY
BEGIN CATCH
    PRINT N'  [ERROR] Test insert that bai: ' + ERROR_MESSAGE();
END CATCH
GO

PRINT N'';
PRINT N'========================================';
PRINT N'HOAN THANH SUA LOI!';
PRINT N'========================================';
PRINT N'';
PRINT N'LUU Y:';
PRINT N'- Database da duoc cap nhat encoding dung';
PRINT N'- Tat ca constraints da duoc tao lai';
PRINT N'- Du lieu cu da duoc cap nhat';
PRINT N'';
PRINT N'BUOC TIEP THEO:';
PRINT N'1. Rebuild solution trong Visual Studio';
PRINT N'2. Chay lai ung dung';
PRINT N'3. Thu tao hoa don moi';
PRINT N'========================================';
GO
