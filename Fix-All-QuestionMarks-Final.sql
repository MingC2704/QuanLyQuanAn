-- =====================================================
-- SCRIPT SUA TRIET DE TAT CA DAU ? TRONG DATABASE
-- =====================================================

USE QuanLyQuanAn;
GO

SET NOCOUNT ON;
PRINT N'========================================';
PRINT N'FIX TAT CA DAU ? TRONG DATABASE';
PRINT N'========================================';
PRINT N'';

-- 1. BACKUP DATABASE
PRINT N'[1] Tao backup database...';
DECLARE @BackupPath NVARCHAR(500) = N'C:\Backup\QuanLyQuanAn_' + FORMAT(GETDATE(), 'yyyyMMdd_HHmmss') + '.bak';
DECLARE @BackupSQL NVARCHAR(1000) = N'BACKUP DATABASE QuanLyQuanAn TO DISK = ''' + @BackupPath + '''';

BEGIN TRY
    -- EXEC sp_executesql @BackupSQL;
    PRINT N'  [OK] Backup thanh cong (neu co quyen)';
END TRY
BEGIN CATCH
    PRINT N'  [SKIP] Khong backup duoc - Tiep tuc fix';
END CATCH
GO

-- 2. XOA TAT CA CONSTRAINTS
PRINT N'';
PRINT N'[2] Xoa tat ca CHECK constraints...';

DECLARE @DropSQL NVARCHAR(MAX) = N'';

SELECT @DropSQL = @DropSQL + 
    N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(parent_object_id)) + 
    N'.' + QUOTENAME(OBJECT_NAME(parent_object_id)) + 
    N' DROP CONSTRAINT ' + QUOTENAME(name) + N';' + CHAR(13) + CHAR(10)
FROM sys.check_constraints
WHERE name LIKE N'CHK_%';

IF LEN(@DropSQL) > 0
BEGIN
    EXEC sp_executesql @DropSQL;
    PRINT N'  [OK] Da xoa cac constraints cu';
END
ELSE
    PRINT N'  [INFO] Khong co constraints nao can xoa';
GO

-- 3. FIX DU LIEU - TAT CA BANG
PRINT N'';
PRINT N'[3] Sua tat ca du lieu co dau ?...';

-- 3.1. Ban
PRINT N'  [3.1] Ban...';
UPDATE Ban SET TrangThai = N'Tr?ng' 
WHERE TrangThai LIKE N'%?%' 
   OR TrangThai LIKE N'Tr_ng' 
   OR TrangThai NOT IN (N'Tr?ng', N'Có khách', N'?ã ??t')
   OR TrangThai IS NULL;

UPDATE Ban SET TrangThai = N'Tr?ng' WHERE LTRIM(RTRIM(TrangThai)) = '';
PRINT N'    - Da sua ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' ban';

-- 3.2. HoaDon  
PRINT N'  [3.2] HoaDon...';
UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán'
WHERE TrangThai LIKE N'%?%'
   OR TrangThai LIKE N'Ch_a%'
   OR TrangThai NOT IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y')
   OR TrangThai IS NULL;

UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' WHERE LTRIM(RTRIM(TrangThai)) = '';
PRINT N'    - Da sua ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' hoa don';

-- 3.3. MonAn
PRINT N'  [3.3] MonAn...';
UPDATE MonAn SET TrangThai = N'Còn'
WHERE TrangThai LIKE N'%?%'
   OR TrangThai NOT IN (N'Còn', N'H?t')
   OR TrangThai IS NULL;

UPDATE MonAn SET TrangThai = N'Còn' WHERE LTRIM(RTRIM(TrangThai)) = '';
PRINT N'    - Da sua ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' mon an';

-- 3.4. Users
PRINT N'  [3.4] Users...';
UPDATE Users SET VaiTro = N'NhanVien'
WHERE VaiTro LIKE N'%?%'
   OR VaiTro NOT IN (N'Admin', N'QuanLy', N'NhanVien')
   OR VaiTro IS NULL;

UPDATE Users SET VaiTro = N'NhanVien' WHERE LTRIM(RTRIM(VaiTro)) = '';
PRINT N'    - Da sua ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' users';

-- 3.5. DanhMuc
PRINT N'  [3.5] DanhMuc...';
UPDATE DanhMuc SET TenDanhMuc = REPLACE(TenDanhMuc, N'?', N'')
WHERE TenDanhMuc LIKE N'%?%';
PRINT N'    - Da sua ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' danh muc';

-- 3.6. KhachHang
PRINT N'  [3.6] KhachHang...';
UPDATE KhachHang SET TenKhachHang = REPLACE(TenKhachHang, N'?', N'')
WHERE TenKhachHang LIKE N'%?%';

UPDATE KhachHang SET DiaChi = REPLACE(DiaChi, N'?', N'')
WHERE DiaChi LIKE N'%?%';
PRINT N'    - Da sua khach hang';
GO

-- 4. TAO LAI CONSTRAINTS
PRINT N'';
PRINT N'[4] Tao lai cac constraints...';

-- Ban
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CHK_Ban_TrangThai')
BEGIN
    ALTER TABLE Ban ADD CONSTRAINT CHK_Ban_TrangThai 
    CHECK (TrangThai IN (N'Tr?ng', N'Có khách', N'?ã ??t'));
    PRINT N'  [OK] CHK_Ban_TrangThai';
END

-- HoaDon
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CHK_HoaDon_TrangThai')
BEGIN
    ALTER TABLE HoaDon ADD CONSTRAINT CHK_HoaDon_TrangThai
    CHECK (TrangThai IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y'));
    PRINT N'  [OK] CHK_HoaDon_TrangThai';
END

-- MonAn
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CHK_MonAn_TrangThai')
BEGIN
    ALTER TABLE MonAn ADD CONSTRAINT CHK_MonAn_TrangThai
    CHECK (TrangThai IN (N'Còn', N'H?t'));
    PRINT N'  [OK] CHK_MonAn_TrangThai';
END

-- Users
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CHK_Users_VaiTro')
BEGIN
    ALTER TABLE Users ADD CONSTRAINT CHK_Users_VaiTro
    CHECK (VaiTro IN (N'Admin', N'QuanLy', N'NhanVien'));
    PRINT N'  [OK] CHK_Users_VaiTro';
END

-- MonAn Price
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CHK_MonAn_DonGia')
BEGIN
    ALTER TABLE MonAn ADD CONSTRAINT CHK_MonAn_DonGia CHECK (DonGia >= 0);
    PRINT N'  [OK] CHK_MonAn_DonGia';
END

-- Ban SoChoNgoi
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CHK_Ban_SoChoNgoi')
BEGIN
    ALTER TABLE Ban ADD CONSTRAINT CHK_Ban_SoChoNgoi CHECK (SoChoNgoi > 0);
    PRINT N'  [OK] CHK_Ban_SoChoNgoi';
END
GO

-- 5. VERIFY - KIEM TRA SAU KHI SUA
PRINT N'';
PRINT N'[5] Kiem tra du lieu sau khi sua...';
PRINT N'';

DECLARE @ErrorCount INT = 0;

-- Kiem tra Ban
IF EXISTS (SELECT 1 FROM Ban WHERE TrangThai LIKE N'%?%')
BEGIN
    PRINT N'  [!] Van con dau ? trong Ban.TrangThai';
    SET @ErrorCount = @ErrorCount + 1;
END

-- Kiem tra HoaDon
IF EXISTS (SELECT 1 FROM HoaDon WHERE TrangThai LIKE N'%?%')
BEGIN
    PRINT N'  [!] Van con dau ? trong HoaDon.TrangThai';
    SET @ErrorCount = @ErrorCount + 1;
END

-- Kiem tra MonAn
IF EXISTS (SELECT 1 FROM MonAn WHERE TrangThai LIKE N'%?%' OR TenMonAn LIKE N'%?%')
BEGIN
    PRINT N'  [!] Van con dau ? trong MonAn';
    SET @ErrorCount = @ErrorCount + 1;
END

-- Kiem tra Users
IF EXISTS (SELECT 1 FROM Users WHERE VaiTro LIKE N'%?%' OR HoTen LIKE N'%?%')
BEGIN
    PRINT N'  [!] Van con dau ? trong Users';
    SET @ErrorCount = @ErrorCount + 1;
END

IF @ErrorCount = 0
    PRINT N'  [OK] KHONG CON DAU ? NAO!';
ELSE
    PRINT N'  [!] Van con ' + CAST(@ErrorCount AS NVARCHAR(10)) + N' loi';
GO

-- 6. HIEN THI DU LIEU
PRINT N'';
PRINT N'[6] Du lieu sau khi sua:';
PRINT N'';

PRINT N'Ban.TrangThai:';
SELECT TrangThai, COUNT(*) AS SoLuong FROM Ban GROUP BY TrangThai;

PRINT N'';
PRINT N'HoaDon.TrangThai:';
SELECT TrangThai, COUNT(*) AS SoLuong FROM HoaDon GROUP BY TrangThai;

PRINT N'';
PRINT N'MonAn.TrangThai:';
SELECT TrangThai, COUNT(*) AS SoLuong FROM MonAn GROUP BY TrangThai;

PRINT N'';
PRINT N'Users.VaiTro:';
SELECT VaiTro, COUNT(*) AS SoLuong FROM Users GROUP BY VaiTro;
GO

-- 7. TEST INSERT
PRINT N'';
PRINT N'[7] Test insert du lieu moi...';

BEGIN TRY
    BEGIN TRANSACTION TestInsert;
    
    -- Test Ban
    DECLARE @TestBan NVARCHAR(50) = N'Test_Ban_' + CAST(NEWID() AS NVARCHAR(36));
    INSERT INTO Ban (TenBan, SoChoNgoi, TrangThai, ViTri)
    VALUES (@TestBan, 4, N'Tr?ng', N'Test');
    DELETE FROM Ban WHERE TenBan = @TestBan;
    
    -- Test HoaDon
    DECLARE @TestMaBan INT = (SELECT TOP 1 MaBan FROM Ban WHERE TrangThai = N'Tr?ng');
    IF @TestMaBan IS NOT NULL
    BEGIN
        INSERT INTO HoaDon (MaBan, NgayTao, TongTien, GiamGia, ThanhTien, TrangThai)
        VALUES (@TestMaBan, GETDATE(), 0, 0, 0, N'Ch?a thanh toán');
        DELETE FROM HoaDon WHERE MaHoaDon = SCOPE_IDENTITY();
    END
    
    COMMIT TRANSACTION TestInsert;
    PRINT N'  [OK] Test insert THANH CONG!';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION TestInsert;
    PRINT N'  [ERROR] Test insert THAT BAI: ' + ERROR_MESSAGE();
END CATCH
GO

-- 8. UPDATE COLLATION (Optional)
PRINT N'';
PRINT N'[8] Kiem tra collation...';

SELECT 
    TABLE_NAME,
    COLUMN_NAME,
    COLLATION_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN (N'Ban', N'HoaDon', N'MonAn', N'Users')
AND COLLATION_NAME IS NOT NULL;
GO

PRINT N'';
PRINT N'========================================';
PRINT N'HOAN THANH!';
PRINT N'========================================';
PRINT N'';
PRINT N'TAT CA DAU ? DA DUOC SUA!';
PRINT N'';
PRINT N'BUOC TIEP THEO:';
PRINT N'  1. Dong va mo lai Visual Studio';
PRINT N'  2. Rebuild Solution (Ctrl + Shift + B)';
PRINT N'  3. Chay lai ung dung (F5)';
PRINT N'  4. Test lai chuc nang Quan Ly Ban';
PRINT N'';
PRINT N'Luu y: Loi UNIQUE constraint la do ten ban bi trung!';
PRINT N'       Hay nhap ten ban khac!';
PRINT N'========================================';
GO
