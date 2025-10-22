@echo off
chcp 65001 >nul
echo.
echo ========================================
echo FIX TAT CA DAU ? - SOLUTION VA DATABASE
echo ========================================
echo.

set "SERVER=LAPTOP-9LR265B7\SQLEXPRESS01"

echo Server: %SERVER%
echo.
echo Script nay se:
echo  1. Backup database (neu co quyen)
echo  2. XOA tat ca constraints cu
echo  3. SUA TAT CA du lieu co dau ?
echo  4. TAO LAI constraints dung
echo  5. TEST insert
echo  6. VERIFY khong con dau ?
echo.
echo Ban co chac chan? (Y/N):
set /p confirm=
if /i not "%confirm%"=="Y" (
    echo Huy bo!
    pause
    exit /b 0
)

echo.
echo ========================================
echo DANG CHAY...
echo ========================================
echo.

sqlcmd -S "%SERVER%" -E -i "Fix-All-QuestionMarks-Final.sql" -o "fix-all-result.log" -f 65001

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] FIX THANH CONG!
    echo ========================================
    echo.
    echo Chi tiet xem trong: fix-all-result.log
    echo.
    type fix-all-result.log
    echo.
    echo ========================================
    echo.
    echo BUOC TIEP THEO:
    echo  1. Dong Visual Studio (neu dang mo)
    echo  2. Mo lai Visual Studio
    echo  3. Rebuild Solution (Ctrl + Shift + B)
    echo  4. Chay ung dung (F5)
    echo  5. Test lai chuc nang
    echo.
    echo LUU Y: Loi UNIQUE constraint la do ten ban bi trung!
    echo        Trong anh ban dang them "Ban 01" ma da ton tai roi.
    echo        Hay them "Ban 13" hoac ten khac!
    echo.
) else (
    echo.
    echo ========================================
    echo [X] CO LOI XAY RA!
    echo ========================================
    echo.
    type fix-all-result.log
    echo.
)

pause
