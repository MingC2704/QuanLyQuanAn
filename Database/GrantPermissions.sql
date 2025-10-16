-- =============================================
-- Script cấp quyền truy cập Database
-- =============================================

USE master
GO

-- OPTION 1: Sử dụng Windows Authentication
-- Cấp quyền cho Windows user hiện tại
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'PC-HACKERSIKE\hackersike123')
BEGIN
    PRINT 'Tạo login cho Windows user...'
    CREATE LOGIN [PC-HACKERSIKE\hackersike123] FROM WINDOWS
END
ELSE
BEGIN
    PRINT 'Login đã tồn tại'
END
GO

USE QuanLyQuanAn
GO

-- Tạo user trong database
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'PC-HACKERSIKE\hackersike123')
BEGIN
    PRINT 'Tạo user trong database...'
    CREATE USER [PC-HACKERSIKE\hackersike123] FOR LOGIN [PC-HACKERSIKE\hackersike123]
END
ELSE
BEGIN
    PRINT 'User đã tồn tại'
END
GO

-- Cấp quyền db_owner
ALTER ROLE db_owner ADD MEMBER [PC-HACKERSIKE\hackersike123]
GO

PRINT 'Cấp quyền thành công!'
GO

-- =============================================
-- OPTION 2: Sử dụng SQL Server Authentication
-- =============================================

USE master
GO

-- Bật SQL Server Authentication (Mixed Mode)
EXEC xp_instance_regwrite N'HKEY_LOCAL_MACHINE', 
     N'Software\Microsoft\MSSQLServer\MSSQLServer',
     N'LoginMode', REG_DWORD, 2
GO

-- Kiểm tra tài khoản 'sa' có enabled không
IF EXISTS (SELECT * FROM sys.server_principals WHERE name = 'sa')
BEGIN
    ALTER LOGIN sa ENABLE
    -- Đặt lại password cho sa (THAY ĐỔI PASSWORD NÀY!)
    ALTER LOGIN sa WITH PASSWORD = '123456'
    PRINT 'Đã enable và đặt password cho tài khoản sa'
END
GO

-- Hoặc tạo login mới
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'QuanAnUser')
BEGIN
    CREATE LOGIN QuanAnUser WITH PASSWORD = '123456', CHECK_POLICY = OFF
    PRINT 'Đã tạo login QuanAnUser'
END
GO

USE QuanLyQuanAn
GO

-- Tạo user cho login mới
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'QuanAnUser')
BEGIN
    CREATE USER QuanAnUser FOR LOGIN QuanAnUser
    ALTER ROLE db_owner ADD MEMBER QuanAnUser
    PRINT 'Đã tạo user QuanAnUser và cấp quyền'
END
GO

-- =============================================
-- Kiểm tra kết nối
-- =============================================
SELECT 
    'Database: QuanLyQuanAn' as Info,
    DB_NAME() as CurrentDatabase,
    SYSTEM_USER as CurrentUser,
    @@SERVERNAME as ServerName
GO

-- Kiểm tra các bảng
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME
GO

PRINT '====================================='
PRINT 'HƯỚNG DẪN SỬ DỤNG:'
PRINT '====================================='
PRINT '1. Nếu dùng Windows Authentication:'
PRINT '   Connection String: Data Source=.;Initial Catalog=QuanLyQuanAn;Integrated Security=True'
PRINT ''
PRINT '2. Nếu dùng SQL Authentication với sa:'
PRINT '   Connection String: Data Source=.;Initial Catalog=QuanLyQuanAn;User ID=sa;Password=123456'
PRINT ''
PRINT '3. Nếu dùng SQL Authentication với QuanAnUser:'
PRINT '   Connection String: Data Source=.;Initial Catalog=QuanLyQuanAn;User ID=QuanAnUser;Password=123456'
PRINT ''
PRINT '⚠️ QUAN TRỌNG: Thay đổi password mặc định 123456 thành password an toàn hơn!'
PRINT '====================================='
GO
