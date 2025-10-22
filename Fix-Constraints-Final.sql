-- =====================================================
-- FIX CONSTRAINT - TAO LAI VOI GIA TRI DUNG
-- =====================================================

USE QuanLyQuanAn;
GO

PRINT N'========================================';
PRINT N'FIX CONSTRAINTS';
PRINT N'========================================';
PRINT N'';

-- 1. DROP TAT CA CONSTRAINTS CU
PRINT N'[1] Drop constraints cu...';

IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_Ban_TrangThai')
BEGIN
    ALTER TABLE Ban DROP CONSTRAINT CHK_Ban_TrangThai;
    PRINT N'  - Da drop CHK_Ban_TrangThai';
END

IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_HoaDon_TrangThai')
BEGIN
    ALTER TABLE HoaDon DROP CONSTRAINT CHK_HoaDon_TrangThai;
    PRINT N'  - Da drop CHK_HoaDon_TrangThai';
END

IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_MonAn_TrangThai')
BEGIN
    ALTER TABLE MonAn DROP CONSTRAINT CHK_MonAn_TrangThai;
    PRINT N'  - Da drop CHK_MonAn_TrangThai';
END

IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_Users_VaiTro')
BEGIN
    ALTER TABLE Users DROP CONSTRAINT CHK_Users_VaiTro;
    PRINT N'  - Da drop CHK_Users_VaiTro';
END
GO

-- 2. TAO LAI CONSTRAINTS DUNG
PRINT N'';
PRINT N'[2] Tao lai constraints dung...';

-- Ban
ALTER TABLE Ban 
ADD CONSTRAINT CHK_Ban_TrangThai 
CHECK (TrangThai IN (N'Tr?ng', N'Có khách', N'?ã ??t'));
PRINT N'  - CHK_Ban_TrangThai OK';

-- HoaDon
ALTER TABLE HoaDon
ADD CONSTRAINT CHK_HoaDon_TrangThai
CHECK (TrangThai IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y'));
PRINT N'  - CHK_HoaDon_TrangThai OK';

-- MonAn
ALTER TABLE MonAn
ADD CONSTRAINT CHK_MonAn_TrangThai
CHECK (TrangThai IN (N'Còn', N'H?t'));
PRINT N'  - CHK_MonAn_TrangThai OK';

-- Users
ALTER TABLE Users
ADD CONSTRAINT CHK_Users_VaiTro
CHECK (VaiTro IN (N'Admin', N'QuanLy', N'NhanVien'));
PRINT N'  - CHK_Users_VaiTro OK';
GO

-- 3. VERIFY
PRINT N'';
PRINT N'[3] Kiem tra constraints moi...';
PRINT N'';

SELECT name, definition
FROM sys.check_constraints
WHERE name LIKE '%TrangThai%' OR name LIKE '%VaiTro%';
GO

-- 4. TEST UPDATE
PRINT N'';
PRINT N'[4] Test update...';

BEGIN TRY
    BEGIN TRANSACTION TestUpdate;
    
    -- Test update Ban
    DECLARE @TestMaBan INT = (SELECT TOP 1 MaBan FROM Ban);
    
    UPDATE Ban SET TrangThai = N'?ã ??t' WHERE MaBan = @TestMaBan;
    PRINT N'  [OK] Update Ban thanh cong';
    
    UPDATE Ban SET TrangThai = N'Tr?ng' WHERE MaBan = @TestMaBan;
    
    -- Test update HoaDon
    DECLARE @TestMaHD INT = (SELECT TOP 1 MaHoaDon FROM HoaDon);
    IF @TestMaHD IS NOT NULL
    BEGIN
        UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' WHERE MaHoaDon = @TestMaHD;
        PRINT N'  [OK] Update HoaDon thanh cong';
    END
    
    ROLLBACK TRANSACTION TestUpdate;
    PRINT N'  [OK] Test hoan tat (rollback)';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION TestUpdate;
    PRINT N'  [ERROR] Test that bai: ' + ERROR_MESSAGE();
END CATCH
GO

PRINT N'';
PRINT N'========================================';
PRINT N'HOAN THANH!';
PRINT N'========================================';
PRINT N'';
PRINT N'Constraints da duoc sua dung!';
PRINT N'Bay gio co the update ban ma khong bi loi!';
PRINT N'========================================';
GO
