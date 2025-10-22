@echo off
chcp 65001 >nul
echo.
echo ========================================
echo RESET TAT CA VE TRANG THAI BAN DAU
echo ========================================
echo.

set "SERVER=LAPTOP-9LR265B7\SQLEXPRESS01"

echo Server: %SERVER%
echo.
echo CANH BAO: Script nay se:
echo  1. XOA TAT CA hoa don
echo  2. XOA TAT CA chi tiet hoa don (mon da order)
echo  3. RESET tat ca ban ve trang thai "Tr?ng"
echo  4. XOA gio vao cua tat ca ban
echo.
echo TAT CA DU LIEU HOA DON SE BI XOA!
echo.
echo Ban co chac chan muon tiep tuc? (Y/N):
set /p confirm=
if /i not "%confirm%"=="Y" (
    echo Huy bo!
    pause
    exit /b 0
)

echo.
echo Dang reset...
sqlcmd -S "%SERVER%" -E -i "Reset-All-To-Default.sql" -o "reset-result.log"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] RESET THANH CONG!
    echo ========================================
    echo.
    echo Chi tiet xem trong: reset-result.log
    echo.
    type reset-result.log
    echo.
    echo ========================================
    echo.
    echo BUOC TIEP THEO:
    echo  1. Chay lai app (F5)
    echo  2. Tat ca ban se o trang thai "Tr?ng"
    echo  3. Khong con hoa don nao
    echo.
) else (
    echo.
    echo ========================================
    echo [X] CO LOI XAY RA!
    echo ========================================
    echo.
    type reset-result.log
    echo.
)

pause
