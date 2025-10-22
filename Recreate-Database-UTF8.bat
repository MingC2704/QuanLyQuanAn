@echo off
chcp 65001 >nul
echo.
echo ========================================
echo TAO LAI DATABASE VOI UTF-8 DUNG
echo ========================================
echo.

set "SERVER=LAPTOP-9LR265B7\SQLEXPRESS01"

echo CANH BAO: Tat ca du lieu hien tai se bi XOA!
echo.
echo Ban co chac chan? (Y/N):
set /p confirm=
if /i not "%confirm%"=="Y" (
    echo Huy bo!
    pause
    exit /b 0
)

echo.
echo [1] Xoa database cu...
sqlcmd -S "%SERVER%" -E -Q "IF EXISTS (SELECT name FROM sys.databases WHERE name = 'QuanLyQuanAn') BEGIN ALTER DATABASE QuanLyQuanAn SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE QuanLyQuanAn; PRINT 'Da xoa'; END"

echo.
echo [2] Tao database moi...
sqlcmd -S "%SERVER%" -E -i "Database_QuanLyQuanAn.sql"

echo.
echo [3] Kiem tra...
sqlcmd -S "%SERVER%" -E -d "QuanLyQuanAn" -Q "SELECT TOP 1 TrangThai, CAST(TrangThai AS VARBINARY(50)) AS Binary FROM Ban" -W

echo.
echo ========================================
echo HOAN THANH!
echo ========================================
echo.
echo BUOC TIEP THEO:
echo  1. Rebuild Solution (Ctrl + Shift + B)
echo  2. Chay app (F5)
echo  3. Test chuc nang
echo.

pause
