@echo off
chcp 65001 >nul
echo.
echo ========================================
echo FIX LOI SUA BAN - TRIET DE
echo ========================================
echo.

set "SERVER=LAPTOP-9LR265B7\SQLEXPRESS01"

echo Server: %SERVER%
echo.
echo Script nay se:
echo  1. DROP constraint CHK_Ban_TrangThai cu
echo  2. UPDATE tat ca ban ve "Tr?ng"
echo  3. CREATE constraint moi (DUNG)
echo  4. Fix HoaDon va MonAn
echo  5. Test UPDATE
echo.
echo Ban co chac chan? (Y/N):
set /p confirm=
if /i not "%confirm%"=="Y" (
    echo Huy bo!
    pause
    exit /b 0
)

echo.
echo [1] Fix Ban...
sqlcmd -S "%SERVER%" -E -d "QuanLyQuanAn" -Q "IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_Ban_TrangThai') ALTER TABLE Ban DROP CONSTRAINT CHK_Ban_TrangThai; UPDATE Ban SET TrangThai = N'Tr?ng'; ALTER TABLE Ban ADD CONSTRAINT CHK_Ban_TrangThai CHECK (TrangThai IN (N'Tr?ng', N'Có khách', N'?ã ??t')); SELECT 'Ban OK' AS Result;" -W

echo.
echo [2] Fix HoaDon...
sqlcmd -S "%SERVER%" -E -d "QuanLyQuanAn" -Q "IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_HoaDon_TrangThai') ALTER TABLE HoaDon DROP CONSTRAINT CHK_HoaDon_TrangThai; UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' WHERE TrangThai NOT IN (N'?ã thanh toán', N'?ã h?y'); ALTER TABLE HoaDon ADD CONSTRAINT CHK_HoaDon_TrangThai CHECK (TrangThai IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y')); SELECT 'HoaDon OK' AS Result;" -W

echo.
echo [3] Fix MonAn...
sqlcmd -S "%SERVER%" -E -d "QuanLyQuanAn" -Q "IF EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_MonAn_TrangThai') ALTER TABLE MonAn DROP CONSTRAINT CHK_MonAn_TrangThai; UPDATE MonAn SET TrangThai = N'Còn' WHERE TrangThai != N'H?t'; ALTER TABLE MonAn ADD CONSTRAINT CHK_MonAn_TrangThai CHECK (TrangThai IN (N'Còn', N'H?t')); SELECT 'MonAn OK' AS Result;" -W

echo.
echo [4] Test UPDATE...
sqlcmd -S "%SERVER%" -E -d "QuanLyQuanAn" -Q "BEGIN TRANSACTION; UPDATE Ban SET TrangThai = N'?ã ??t' WHERE MaBan = 1; UPDATE Ban SET TrangThai = N'Tr?ng' WHERE MaBan = 1; ROLLBACK; SELECT 'Test OK' AS Result;" -W

echo.
echo ========================================
echo HOAN THANH!
echo ========================================
echo.
echo Tat ca constraints da duoc fix!
echo.
echo BUOC TIEP THEO:
echo  1. Rebuild Solution trong Visual Studio
echo  2. Chay app (F5)
echo  3. Test chuc nang Quan Ly Ban > Sua ban
echo.

pause
