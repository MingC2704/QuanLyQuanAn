@echo off
chcp 65001 >nul
echo.
echo ========================================
echo REBUILD PROJECT - DUNG MSBUILD
echo ========================================
echo.

cd /d "C:\Users\HP\Source\Repos\QuanLyQuanAn"

echo [1/4] Xoa file cu va cache...
del /F /Q "QuanLyQuanAn.GUI\FormBaoCaoHoaDon.*" 2>nul
rmdir /S /Q "QuanLyQuanAn.GUI\obj" 2>nul
rmdir /S /Q "QuanLyQuanAn.GUI\bin" 2>nul
rmdir /S /Q "QuanLyQuanAn.BUS\obj" 2>nul
rmdir /S /Q "QuanLyQuanAn.BUS\bin" 2>nul
rmdir /S /Q "QuanLyQuanAn.DAL\obj" 2>nul
rmdir /S /Q "QuanLyQuanAn.DAL\bin" 2>nul
echo     Done!

echo.
echo [2/4] Fix project file...
powershell -ExecutionPolicy Bypass -File "Fix-Project-Remove-Old-Form.ps1"
echo     Done!

echo.
echo [3/4] Tim MSBuild...
set "MSBUILD="
if exist "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" (
    set "MSBUILD=C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
    echo     Found: Visual Studio 2022 Community
) else if exist "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe" (
    set "MSBUILD=C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe"
    echo     Found: Visual Studio 2022 Professional
) else if exist "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe" (
    set "MSBUILD=C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe"
    echo     Found: Visual Studio 2019
) else (
    echo     [ERROR] Khong tim thay MSBuild!
    echo     Hay cai Visual Studio hoac Build Tools
    pause
    exit /b 1
)

echo.
echo [4/4] Build solution voi MSBuild...
echo.
"%MSBUILD%" QuanLyQuanAn.sln /t:Rebuild /p:Configuration=Debug /p:Platform="Any CPU" /v:minimal

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] BUILD THANH CONG!
    echo ========================================
    echo.
    echo Output: QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.GUI.exe
    echo.
    echo Ban co the:
    echo  1. Mo Visual Studio
    echo  2. Chay app (F5)
    echo  3. Test form Bao Cao Thong Ke
    echo.
) else (
    echo.
    echo ========================================
    echo [X] BUILD CO LOI!
    echo ========================================
    echo.
    echo Thu cach khac:
    echo  1. Mo Visual Studio
    echo  2. Solution Explorer ^> Chuot phai QuanLyQuanAn.GUI
    echo  3. Chon "Unload Project"
    echo  4. Chon "Reload Project"
    echo  5. Rebuild Solution (Ctrl+Shift+B)
    echo.
)

pause
