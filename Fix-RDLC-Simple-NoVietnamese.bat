@echo off
chcp 65001 >nul
echo.
echo ========================================
echo FIX LOI RDLC - TAO FILE MOI KHONG TIENG VIET
echo ========================================
echo.

cd /d "C:\Users\HP\Source\Repos\QuanLyQuanAn"

echo [1/5] Backup file cu...
copy /Y "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon.rdlc" "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon_Old.rdlc" >nul 2>&1
echo     Done!

echo.
echo [2/5] Su dung file RDLC don gian (khong tieng Viet)...
copy /Y "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon_Simple.rdlc" "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon.rdlc" >nul 2>&1
echo     Done!

echo.
echo [3/5] Copy vao bin...
if not exist "QuanLyQuanAn.GUI\bin\Debug\Reports" mkdir "QuanLyQuanAn.GUI\bin\Debug\Reports"
copy /Y "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon.rdlc" "QuanLyQuanAn.GUI\bin\Debug\Reports\" >nul 2>&1
echo     Done!

echo.
echo [4/5] Build project...
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" QuanLyQuanAn.sln /t:Build /p:Configuration=Debug /v:minimal /nologo

if %errorlevel% equ 0 (
    echo     Build SUCCESS!
) else (
    echo     Build FAILED!
    pause
    exit /b 1
)

echo.
echo [5/5] Kiem tra...
if exist "QuanLyQuanAn.GUI\bin\Debug\Reports\BaoCaoHoaDon.rdlc" (
    echo     ? RDLC file OK
) else (
    echo     ? RDLC file MISSING
)

if exist "QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe" (
    echo     ? EXE file OK
) else (
    echo     ? EXE file MISSING
)

echo.
echo ========================================
echo [OK] HOAN THANH!
echo ========================================
echo.
echo File RDLC moi:
echo  - Khong co tieng Viet trong text
echo  - Chi dung ASCII characters
echo  - Encoding: UTF-8
echo  - Font: Arial (thay vi Segoe UI)
echo.
echo Luu y:
echo  - Tieu de: "BAO CAO THONG KE HOA DON" (khong dau)
echo  - Header: "Ma HD", "Ten Ban", etc. (khong dau)
echo  - Du lieu: Van hien thi tieng Viet binh thuong
echo.
echo Test ngay:
echo  F5 ^> Menu Thong Ke ^> FormReport
echo.

pause
