@echo off
chcp 65001 >nul
echo.
echo ========================================
echo REBUILD VA FIX PROJECT
echo ========================================
echo.

cd /d "C:\Users\HP\Source\Repos\QuanLyQuanAn"

echo [1/5] Xoa file cu...
del /F /Q "QuanLyQuanAn.GUI\FormBaoCaoHoaDon.*" 2>nul
del /F /Q "QuanLyQuanAn.GUI\obj\*.*" /S /Q 2>nul
del /F /Q "QuanLyQuanAn.GUI\bin\*.*" /S /Q 2>nul
echo     Done!

echo.
echo [2/5] Fix project file...
powershell -ExecutionPolicy Bypass -File "Fix-Project-Remove-Old-Form.ps1"
echo     Done!

echo.
echo [3/5] Clean solution...
dotnet clean QuanLyQuanAn.sln --configuration Debug >nul 2>&1
echo     Done!

echo.
echo [4/5] Restore packages...
dotnet restore QuanLyQuanAn.sln >nul 2>&1
echo     Done!

echo.
echo [5/5] Build solution...
dotnet build QuanLyQuanAn.sln --configuration Debug

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] BUILD THANH CONG!
    echo ========================================
    echo.
    echo Ban co the:
    echo  1. Mo Visual Studio
    echo  2. Chay app (F5)
    echo  3. Test form Thong Ke
    echo.
) else (
    echo.
    echo ========================================
    echo [X] BUILD THAT BAI!
    echo ========================================
    echo.
    echo Hay thu:
    echo  1. Dong Visual Studio
    echo  2. Xoa thu muc bin va obj
    echo  3. Mo lai Visual Studio
    echo  4. Rebuild Solution
    echo.
)

pause
