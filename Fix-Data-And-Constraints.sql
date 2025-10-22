-- =====================================================
-- FIX DU LIEU ROI TAO LAI CONSTRAINTS
-- =====================================================

USE QuanLyQuanAn;
GO

PRINT N'========================================';
PRINT N'FIX DU LIEU VA CONSTRAINTS';
PRINT N'========================================';
PRINT N'';

-- 1. DROP CONSTRAINTS
PRINT N'[1] Drop constraints...';
BEGIN TRY
    IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_Ban_TrangThai')
        ALTER TABLE Ban DROP CONSTRAINT CHK_Ban_TrangThai;
    IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_HoaDon_TrangThai')
        ALTER TABLE HoaDon DROP CONSTRAINT CHK_HoaDon_TrangThai;
    IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_MonAn_TrangThai')
        ALTER TABLE MonAn DROP CONSTRAINT CHK_MonAn_TrangThai;
    IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_Users_VaiTro')
        ALTER TABLE Users DROP CONSTRAINT CHK_Users_VaiTro;
    PRINT N'  OK';
END TRY
BEGIN CATCH
    PRINT N'  Error: ' + ERROR_MESSAGE();
END CATCH
GO

-- 2. UPDATE DU LIEU
PRINT N'';
PRINT N'[2] Update du lieu...';

-- Fix Ban
PRINT N'  - Ban...';
UPDATE Ban SET TrangThai = N'Tr?ng';
PRINT N'    ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + N' rows';

-- Fix HoaDon
PRINT N'  - HoaDon...';
UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán'
WHERE TrangThai NOT IN (N'?ã thanh toán', N'?ã h?y');
PRINT N'    ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + N' rows';

-- Fix MonAn
PRINT N'  - MonAn...';
UPDATE MonAn SET TrangThai = N'Còn'
WHERE TrangThai != N'H?t';
PRINT N'    ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + N' rows';

-- Fix Users
PRINT N'  - Users...';
UPDATE Users SET VaiTro = N'NhanVien'
WHERE VaiTro NOT IN (N'Admin', N'QuanLy');
PRINT N'    ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + N' rows';
GO

-- 3. TAO CONSTRAINTS MOI
PRINT N'';
PRINT N'[3] Tao constraints moi...';

BEGIN TRY
    ALTER TABLE Ban 
    ADD CONSTRAINT CHK_Ban_TrangThai 
    CHECK (TrangThai IN (N'Tr?ng', N'Có khách', N'?ã ??t'));
    PRINT N'  - CHK_Ban_TrangThai OK';
END TRY
BEGIN CATCH
    PRINT N'  - CHK_Ban_TrangThai Error: ' + ERROR_MESSAGE();
END CATCH

BEGIN TRY
    ALTER TABLE HoaDon
    ADD CONSTRAINT CHK_HoaDon_TrangThai
    CHECK (TrangThai IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y'));
    PRINT N'  - CHK_HoaDon_TrangThai OK';
END TRY
BEGIN CATCH
    PRINT N'  - CHK_HoaDon_TrangThai Error: ' + ERROR_MESSAGE();
END CATCH

BEGIN TRY
    ALTER TABLE MonAn
    ADD CONSTRAINT CHK_MonAn_TrangThai
    CHECK (TrangThai IN (N'Còn', N'H?t'));
    PRINT N'  - CHK_MonAn_TrangThai OK';
END TRY
BEGIN CATCH
    PRINT N'  - CHK_MonAn_TrangThai Error: ' + ERROR_MESSAGE();
END CATCH

BEGIN TRY
    ALTER TABLE Users
    ADD CONSTRAINT CHK_Users_VaiTro
    CHECK (VaiTro IN (N'Admin', N'QuanLy', N'NhanVien'));
    PRINT N'  - CHK_Users_VaiTro OK';
END TRY
BEGIN CATCH
    PRINT N'  - CHK_Users_VaiTro Error: ' + ERROR_MESSAGE();
END CATCH
GO

-- 4. VERIFY
PRINT N'';
PRINT N'[4] Verify...';
SELECT name, definition
FROM sys.check_constraints
WHERE name LIKE 'CHK_%TrangThai' OR name LIKE 'CHK_%VaiTro';
GO

PRINT N'';
PRINT N'========================================';
PRINT N'HOAN THANH!';
PRINT N'========================================';
GO
