@echo off
chcp 65001 >nul
echo.
echo ========================================
echo FIX LOI DAU ? - PHIEN BAN MANH
echo ========================================
echo.

REM Server cua ban
set "SERVER=LAPTOP-9LR265B7\SQLEXPRESS01"

echo Server: %SERVER%
echo.
echo Script nay se:
echo  1. XOA TAT CA constraints cu
echo  2. SUA TAT CA du lieu co dau ?
echo  3. TAO LAI constraints dung
echo  4. TEST insert du lieu moi
echo  5. KIEM TRA khong con dau ?
echo.
echo Nhan phim bat ky de tiep tuc hoac Ctrl+C de huy...
pause >nul

echo.
echo Dang chay script...
sqlcmd -S "%SERVER%" -E -i "Fix-QuestionMark-Final.sql" -o "fix-result.log"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] FIX THANH CONG!
    echo ========================================
    echo.
    echo Ket qua da duoc luu vao: fix-result.log
    echo.
    echo Chi tiet:
    type fix-result.log
    echo.
    echo ========================================
    echo.
    echo BUOC TIEP THEO:
    echo  1. Mo Visual Studio
    echo  2. Rebuild Solution (Ctrl + Shift + B)
    echo  3. Chay ung dung (F5)
    echo  4. Chon ban va thu order mon
    echo.
    echo Neu van bi loi, xem file: fix-result.log
    echo.
) else (
    echo.
    echo ========================================
    echo [X] CO LOI XAY RA!
    echo ========================================
    echo.
    echo Chi tiet loi xem trong file: fix-result.log
    echo.
    type fix-result.log
    echo.
    echo GOI Y:
    echo  1. Kiem tra SQL Server dang chay
    echo  2. Kiem tra connection string dung
    echo  3. Chay cmd AS ADMINISTRATOR
    echo.
)

echo.
echo Nhan phim bat ky de thoat...
pause >nul
