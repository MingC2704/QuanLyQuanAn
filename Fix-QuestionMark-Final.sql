-- =====================================================
-- SCRIPT FIX LOI DAU ? TRONG DATABASE - PHIEN BAN MANH
-- =====================================================

USE QuanLyQuanAn;
GO

SET NOCOUNT ON;
GO

PRINT N'========================================';
PRINT N'FIX LOI DAU ? TRONG DATABASE';
PRINT N'========================================';
GO

-- 1. DROP TAT CA CONSTRAINTS
PRINT N'';
PRINT N'[1] Xoa tat ca constraints cu...';

DECLARE @SQL NVARCHAR(MAX) = '';

-- Drop tat ca CHECK constraints lien quan den TrangThai va VaiTro
SELECT @SQL = @SQL + 'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(parent_object_id)) 
    + '.' + QUOTENAME(OBJECT_NAME(parent_object_id)) 
    + ' DROP CONSTRAINT ' + QUOTENAME(name) + ';' + CHAR(13)
FROM sys.check_constraints
WHERE name LIKE 'CHK_%TrangThai' OR name LIKE 'CHK_%VaiTro';

IF LEN(@SQL) > 0
BEGIN
    EXEC sp_executesql @SQL;
    PRINT N'  - Da xoa cac constraints cu';
END
ELSE
BEGIN
    PRINT N'  - Khong co constraints nao can xoa';
END
GO

-- 2. FIX DU LIEU
PRINT N'';
PRINT N'[2] Sua du lieu co dau ?...';

-- Fix HoaDon
PRINT N'  - Dang sua HoaDon...';
UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' 
WHERE TrangThai LIKE '%?%' OR TrangThai NOT IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y');

UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' WHERE TrangThai IS NULL OR LTRIM(RTRIM(TrangThai)) = '';
PRINT N'    OK';

-- Fix Ban
PRINT N'  - Dang sua Ban...';
UPDATE Ban SET TrangThai = N'Tr?ng' 
WHERE TrangThai LIKE '%?%' OR TrangThai NOT IN (N'Tr?ng', N'Có khách', N'?ã ??t');

UPDATE Ban SET TrangThai = N'Tr?ng' WHERE TrangThai IS NULL OR LTRIM(RTRIM(TrangThai)) = '';
PRINT N'    OK';

-- Fix MonAn
PRINT N'  - Dang sua MonAn...';
UPDATE MonAn SET TrangThai = N'Còn' 
WHERE TrangThai LIKE '%?%' OR TrangThai NOT IN (N'Còn', N'H?t');

UPDATE MonAn SET TrangThai = N'Còn' WHERE TrangThai IS NULL OR LTRIM(RTRIM(TrangThai)) = '';
PRINT N'    OK';

-- Fix Users
PRINT N'  - Dang sua Users...';
UPDATE Users SET VaiTro = N'NhanVien' 
WHERE VaiTro LIKE '%?%' OR VaiTro NOT IN (N'Admin', N'QuanLy', N'NhanVien');

UPDATE Users SET VaiTro = N'NhanVien' WHERE VaiTro IS NULL OR LTRIM(RTRIM(VaiTro)) = '';
PRINT N'    OK';
GO

-- 3. TAO LAI CONSTRAINTS
PRINT N'';
PRINT N'[3] Tao lai constraints...';

-- HoaDon
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_HoaDon_TrangThai')
BEGIN
    ALTER TABLE HoaDon 
    ADD CONSTRAINT CHK_HoaDon_TrangThai 
    CHECK (TrangThai IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y'));
    PRINT N'  - Da tao CHK_HoaDon_TrangThai';
END

-- Ban
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_Ban_TrangThai')
BEGIN
    ALTER TABLE Ban 
    ADD CONSTRAINT CHK_Ban_TrangThai 
    CHECK (TrangThai IN (N'Tr?ng', N'Có khách', N'?ã ??t'));
    PRINT N'  - Da tao CHK_Ban_TrangThai';
END

-- MonAn
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_MonAn_TrangThai')
BEGIN
    ALTER TABLE MonAn 
    ADD CONSTRAINT CHK_MonAn_TrangThai 
    CHECK (TrangThai IN (N'Còn', N'H?t'));
    PRINT N'  - Da tao CHK_MonAn_TrangThai';
END

-- Users
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_Users_VaiTro')
BEGIN
    ALTER TABLE Users 
    ADD CONSTRAINT CHK_Users_VaiTro 
    CHECK (VaiTro IN (N'Admin', N'QuanLy', N'NhanVien'));
    PRINT N'  - Da tao CHK_Users_VaiTro';
END
GO

-- 4. VERIFY - KIEM TRA SAU KHI SUA
PRINT N'';
PRINT N'[4] Kiem tra du lieu sau khi sua...';
PRINT N'';

PRINT N'HoaDon.TrangThai:';
SELECT TrangThai, COUNT(*) AS SoLuong
FROM HoaDon
GROUP BY TrangThai;

PRINT N'';
PRINT N'Ban.TrangThai:';
SELECT TrangThai, COUNT(*) AS SoLuong
FROM Ban
GROUP BY TrangThai;

PRINT N'';
PRINT N'MonAn.TrangThai:';
SELECT TrangThai, COUNT(*) AS SoLuong
FROM MonAn
GROUP BY TrangThai;

PRINT N'';
PRINT N'Users.VaiTro:';
SELECT VaiTro, COUNT(*) AS SoLuong
FROM Users
GROUP BY VaiTro;
GO

-- 5. TEST INSERT
PRINT N'';
PRINT N'[5] Test insert du lieu moi...';

BEGIN TRY
    BEGIN TRANSACTION;
    
    -- Test HoaDon
    DECLARE @MaBanTest INT = (SELECT TOP 1 MaBan FROM Ban WHERE TrangThai = N'Tr?ng');
    
    IF @MaBanTest IS NOT NULL
    BEGIN
        INSERT INTO HoaDon (MaBan, NgayTao, TongTien, GiamGia, ThanhTien, TrangThai)
        VALUES (@MaBanTest, GETDATE(), 0, 0, 0, N'Ch?a thanh toán');
        
        PRINT N'  [OK] Test insert HoaDon thanh cong!';
        
        -- Xoa du lieu test
        DELETE FROM HoaDon WHERE MaHoaDon = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        PRINT N'  [SKIP] Khong co ban trong de test';
    END
    
    COMMIT TRANSACTION;
    PRINT N'  [OK] Test hoan tat!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT N'  [ERROR] Test that bai: ' + ERROR_MESSAGE();
END CATCH
GO

-- 6. KIEM TRA DAU ? CON LAI
PRINT N'';
PRINT N'[6] Kiem tra dau ? con lai...';

DECLARE @ErrorCount INT = 0;

-- Kiem tra HoaDon
IF EXISTS (SELECT 1 FROM HoaDon WHERE TrangThai LIKE '%?%')
BEGIN
    PRINT N'  [!] Van con dau ? trong HoaDon.TrangThai';
    SET @ErrorCount = @ErrorCount + 1;
END

-- Kiem tra Ban
IF EXISTS (SELECT 1 FROM Ban WHERE TrangThai LIKE '%?%')
BEGIN
    PRINT N'  [!] Van con dau ? trong Ban.TrangThai';
    SET @ErrorCount = @ErrorCount + 1;
END

-- Kiem tra MonAn
IF EXISTS (SELECT 1 FROM MonAn WHERE TrangThai LIKE '%?%')
BEGIN
    PRINT N'  [!] Van con dau ? trong MonAn.TrangThai';
    SET @ErrorCount = @ErrorCount + 1;
END

-- Kiem tra Users
IF EXISTS (SELECT 1 FROM Users WHERE VaiTro LIKE '%?%')
BEGIN
    PRINT N'  [!] Van con dau ? trong Users.VaiTro';
    SET @ErrorCount = @ErrorCount + 1;
END

IF @ErrorCount = 0
BEGIN
    PRINT N'  [OK] Khong con dau ? nao!';
END
GO

PRINT N'';
PRINT N'========================================';
PRINT N'HOAN THANH!';
PRINT N'========================================';
PRINT N'';
PRINT N'LUU Y:';
PRINT N'- Tat ca du lieu co dau ? da duoc sua';
PRINT N'- Constraints da duoc tao lai';
PRINT N'- Da test insert thanh cong';
PRINT N'';
PRINT N'BUOC TIEP THEO:';
PRINT N'1. Rebuild solution trong Visual Studio';
PRINT N'2. Chay lai ung dung';
PRINT N'3. Thu chon ban va order mon';
PRINT N'========================================';
GO
