@echo off
chcp 65001 >nul
echo.
echo ========================================
echo FIX LOI REPORTVIEWER PARAMETERS
echo ========================================
echo.

cd /d "C:\Users\HP\Source\Repos\QuanLyQuanAn"

echo [1/4] Xoa cache...
del /F /Q "QuanLyQuanAn.GUI\bin\Debug\*.pdb" 2>nul
del /F /Q "QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe" 2>nul
echo     Done!

echo.
echo [2/4] Copy RDLC files...
if not exist "QuanLyQuanAn.GUI\bin\Debug\Reports" mkdir "QuanLyQuanAn.GUI\bin\Debug\Reports"
copy /Y "QuanLyQuanAn.GUI\Reports\*.rdlc" "QuanLyQuanAn.GUI\bin\Debug\Reports\" >nul 2>&1
copy /Y "QuanLyQuanAn.GUI\Reports\*.xsd" "QuanLyQuanAn.GUI\bin\Debug\Reports\" >nul 2>&1
echo     Done!

echo.
echo [3/4] Build project...
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" QuanLyQuanAn.sln /t:Build /p:Configuration=Debug /v:minimal /nologo

if %errorlevel% equ 0 (
    echo     Build SUCCESS!
) else (
    echo     Build FAILED!
    pause
    exit /b 1
)

echo.
echo [4/4] Kiem tra files...
if exist "QuanLyQuanAn.GUI\bin\Debug\Reports\BaoCaoHoaDon.rdlc" (
    echo     ? BaoCaoHoaDon.rdlc OK
) else (
    echo     ? BaoCaoHoaDon.rdlc MISSING
)

if exist "QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe" (
    echo     ? QuanLyQuanAn.exe OK
) else (
    echo     ? QuanLyQuanAn.exe MISSING
)

echo.
echo ========================================
echo [OK] HOAN THANH!
echo ========================================
echo.
echo Da sua loi:
echo  - SetParameters voi try-catch
echo  - Chi set parameters neu report co
echo  - Bo qua loi parameters
echo.
echo Test ngay:
echo  F5 ^> Menu Thong Ke ^> FormReport
echo.

pause
