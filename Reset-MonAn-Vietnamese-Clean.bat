@echo off
chcp 65001 >nul
echo.
echo ========================================
echo XOA VA TAO LAI MON AN - TIENG VIET CHUAN
echo ========================================
echo.

set "SERVER=LAPTOP-9LR265B7\SQLEXPRESS01"

echo Server: %SERVER%
echo Database: QuanLyQuanAn
echo.
echo CANH BAO: Script nay se:
echo  1. XOA TAT CA chi tiet hoa don
echo  2. XOA TAT CA mon an cu
echo  3. THEM LAI 22 mon an moi (tieng Viet chuan)
echo.
echo TAT CA DU LIEU HOA DON VA CHI TIET SE BI XOA!
echo.
echo Ban co chac chan muon tiep tuc? (Y/N):
set /p confirm=
if /i not "%confirm%"=="Y" (
    echo Huy bo!
    pause
    exit /b 0
)

echo.
echo Dang xoa va tao lai mon an...
sqlcmd -S "%SERVER%" -E -i "Reset-MonAn-Vietnamese-Clean.sql" -o "reset-monan-result.log"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] THANH CONG!
    echo ========================================
    echo.
    echo Chi tiet xem trong: reset-monan-result.log
    echo.
    type reset-monan-result.log
    echo.
    echo ========================================
    echo.
    echo BUOC TIEP THEO:
    echo  1. Rebuild Solution trong Visual Studio
    echo  2. Chay lai app (F5)
    echo  3. Tat ca mon an hien thi tieng Viet chuan!
    echo.
) else (
    echo.
    echo ========================================
    echo [X] CO LOI XAY RA!
    echo ========================================
    echo.
    type reset-monan-result.log
    echo.
)

pause
