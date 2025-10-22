@echo off
chcp 65001 >nul
REM =====================================================
REM SCRIPT SUA LOI ENCODING DATABASE
REM =====================================================

echo ========================================
echo SUA LOI ENCODING DATABASE QuanLyQuanAn
echo ========================================
echo.

REM Kiem tra sqlcmd
where sqlcmd >nul 2>&1
if %errorlevel% neq 0 (
    echo [X] sqlcmd khong duoc cai dat!
    echo Vui long cai dat SQL Server Command Line Tools
    pause
    exit /b 1
)

REM Kiem tra file SQL
if not exist "Fix-Database-Encoding.sql" (
    echo [X] Khong tim thay file Fix-Database-Encoding.sql
    pause
    exit /b 1
)

echo [1] Dang chay script sua loi...
echo.

REM Chay voi server cua ban
set "SERVER=LAPTOP-9LR265B7\SQLEXPRESS01"

echo Server: %SERVER%
echo.

sqlcmd -S "%SERVER%" -E -i "Fix-Database-Encoding.sql"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] SUA LOI THANH CONG!
    echo ========================================
    echo.
    echo Da cap nhat:
    echo  - Constraints voi encoding dung
    echo  - Du lieu cu da duoc sua
    echo  - Test insert thanh cong
    echo.
    echo BUOC TIEP THEO:
    echo  1. Rebuild solution
    echo  2. Chay lai ung dung
    echo  3. Thu chuc nang ban hang
    echo.
) else (
    echo.
    echo [X] CO LOI XAY RA!
    echo Vui long kiem tra log ben tren.
    echo.
)

pause
