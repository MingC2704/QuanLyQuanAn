@echo off
chcp 65001 >nul
echo.
echo ========================================
echo SUA LOI TIENG VIET - TOAN BO DATABASE
echo ========================================
echo.

set "SERVER=LAPTOP-9LR265B7\SQLEXPRESS01"

echo Server: %SERVER%
echo.
echo Script nay se sua tat ca loi tieng Viet:
echo  - Mon an
echo  - Ban
echo  - Danh muc
echo  - Hoa don
echo  - Users
echo.
echo Ban co chac chan? (Y/N):
set /p confirm=
if /i not "%confirm%"=="Y" (
    echo Huy bo!
    pause
    exit /b 0
)

echo.
echo Dang sua loi tieng Viet...
sqlcmd -S "%SERVER%" -E -i "Fix-Vietnamese-Encoding-Complete.sql" -o "fix-vietnamese-result.log"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] SUA LOI THANH CONG!
    echo ========================================
    echo.
    echo Chi tiet xem trong: fix-vietnamese-result.log
    echo.
    type fix-vietnamese-result.log
    echo.
    echo ========================================
    echo.
    echo BUOC TIEP THEO:
    echo  1. Rebuild Solution trong Visual Studio
    echo  2. Chay lai app (F5)
    echo  3. Tat ca tieng Viet se hien thi dung!
    echo.
) else (
    echo.
    echo ========================================
    echo [X] CO LOI XAY RA!
    echo ========================================
    echo.
    type fix-vietnamese-result.log
    echo.
)

pause
