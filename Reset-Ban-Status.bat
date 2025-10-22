@echo off
chcp 65001 >nul
echo ========================================
echo RESET TRANG THAI BAN VE TRONG
echo ========================================
echo.

REM Server cua ban
set "SERVER=LAPTOP-9LR265B7\SQLEXPRESS01"

echo Server: %SERVER%
echo.
echo Chuc nang nay se:
echo  1. Reset tat ca ban ve trang thai "Trong"
echo  2. Xoa gio vao cua tat ca ban
echo  3. Huy cac hoa don chua thanh toan
echo.
echo Ban co chac chan muon tiep tuc? (Y/N):
set /p confirm=
if /i not "%confirm%"=="Y" (
    echo Huy bo!
    pause
    exit /b 0
)

echo.
echo Dang chay script...
sqlcmd -S "%SERVER%" -E -i "Reset-Ban-Status.sql"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] RESET THANH CONG!
    echo ========================================
    echo.
    echo Tat ca ban da duoc reset ve trang thai "Trong"
    echo.
    echo BUOC TIEP THEO:
    echo  1. Chay lai ung dung
    echo  2. Vo form Ban Hang
    echo  3. Kiem tra mau ban: Trang = Trong
    echo.
) else (
    echo.
    echo [X] CO LOI XAY RA!
    echo.
)

pause
