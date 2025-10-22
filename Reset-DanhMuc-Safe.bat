@echo off
chcp 65001 >nul
echo.
echo ========================================
echo XOA DANH MUC CU VA THEM MOI AN TOAN
echo ========================================
echo.

cd /d "%~dp0"

echo Chon phien ban:
echo.
echo [1] Khong dung tieng Viet (Mon Chinh, Mon Phu...)
echo [2] Co dung tieng Viet (Mon Chinh, Mon Phu...)
echo.

set /p choice="Nhap lua chon (1 hoac 2): "

if "%choice%"=="1" (
    echo.
    echo Chay script khong tieng Viet...
    sqlcmd -S .\SQLEXPRESS -i "Reset-DanhMuc-Safe.sql"
) else if "%choice%"=="2" (
    echo.
    echo Chay script co tieng Viet UTF-8...
    sqlcmd -S .\SQLEXPRESS -i "Reset-DanhMuc-UTF8.sql"
) else (
    echo.
    echo Lua chon khong hop le!
    pause
    exit /b 1
)

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] THANH CONG!
    echo ========================================
    echo.
    echo Da xoa danh muc cu va them moi.
    echo.
    echo Luu y:
    echo  - Tat ca MonAn.MaDanhMuc = NULL
    echo  - Can mo app va cap nhat lai MonAn
    echo  - Chon danh muc cho tung mon an
    echo.
) else (
    echo.
    echo ========================================
    echo [X] THAT BAI!
    echo ========================================
    echo.
    echo Kiem tra:
    echo  1. SQL Server da chay?
    echo  2. Database QuanLyQuanAnDB ton tai?
    echo  3. Connection string dung?
    echo.
)

pause
