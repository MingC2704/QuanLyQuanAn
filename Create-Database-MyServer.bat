@echo off
REM =====================================================
REM TAO DATABASE CHO SQL SERVER EXPRESS SQLEXPRESS01
REM =====================================================

echo ========================================
echo TAO DATABASE QuanLyQuanAn
echo Server: LAPTOP-9LR265B7\SQLEXPRESS01
echo ========================================
echo.

REM Kiem tra file SQL
if not exist "Database_QuanLyQuanAn.sql" (
    echo [X] Khong tim thay file Database_QuanLyQuanAn.sql
    pause
    exit /b 1
)

REM Kiem tra sqlcmd
where sqlcmd >nul 2>&1
if %errorlevel% neq 0 (
    echo [X] sqlcmd khong duoc cai dat!
    echo Vui long cai dat SQL Server Command Line Tools
    pause
    exit /b 1
)

echo [1] Kiem tra ket noi den SQL Server...
sqlcmd -S "LAPTOP-9LR265B7\SQLEXPRESS01" -E -Q "SELECT @@VERSION" -b >nul 2>&1
if %errorlevel% neq 0 (
    echo [X] Khong the ket noi den SQL Server!
    echo.
    echo Vui long kiem tra:
    echo   1. SQL Server dang chay
    echo   2. Instance name dung: SQLEXPRESS01
    echo   3. Windows Authentication duoc bat
    echo.
    echo De kiem tra service:
    echo   sc query MSSQL$SQLEXPRESS01
    echo.
    pause
    exit /b 1
)

echo [OK] Ket noi thanh cong!
echo.

echo [2] Dang tao database...
sqlcmd -S "LAPTOP-9LR265B7\SQLEXPRESS01" -E -i "Database_QuanLyQuanAn.sql" -o "database_creation.log"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] TAO DATABASE THANH CONG!
    echo ========================================
    echo.
    echo Database: QuanLyQuanAn
    echo Server: LAPTOP-9LR265B7\SQLEXPRESS01
    echo.
    echo Connection string:
    echo Data Source=LAPTOP-9LR265B7\SQLEXPRESS01;Initial Catalog=QuanLyQuanAn;Integrated Security=True
    echo.
    echo File App.config da duoc cap nhat!
    echo.
    echo BUOC TIEP THEO:
    echo   1. Rebuild solution trong Visual Studio
    echo   2. Chay ung dung (F5)
    echo   3. Dang nhap: admin / admin
    echo.
) else (
    echo.
    echo [X] LOI KHI TAO DATABASE!
    echo Chi tiet loi xem trong file: database_creation.log
    echo.
    type database_creation.log
    echo.
)

pause
