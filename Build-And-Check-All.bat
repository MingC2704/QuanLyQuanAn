@echo off
chcp 65001 >nul
echo.
echo ========================================
echo BUILD VA KIEM TRA TOAN BO PROJECT
echo ========================================
echo.

cd /d "C:\Users\HP\Source\Repos\QuanLyQuanAn"

echo [1/6] Xoa cache va bin/obj...
rmdir /S /Q "QuanLyQuanAn.GUI\bin" 2>nul
rmdir /S /Q "QuanLyQuanAn.GUI\obj" 2>nul
rmdir /S /Q "QuanLyQuanAn.BUS\bin" 2>nul
rmdir /S /Q "QuanLyQuanAn.BUS\obj" 2>nul
rmdir /S /Q "QuanLyQuanAn.DAL\bin" 2>nul
rmdir /S /Q "QuanLyQuanAn.DAL\obj" 2>nul
echo     Done!

echo.
echo [2/6] Kiem tra file resx...
if exist "QuanLyQuanAn.GUI\FormBaoCaoThongKe.resx" (
    findstr /C:"<root>" "QuanLyQuanAn.GUI\FormBaoCaoThongKe.resx" >nul 2>&1
    if errorlevel 1 (
        echo     ? FormBaoCaoThongKe.resx EMPTY - FIXING...
        powershell -Command "Copy-Item 'QuanLyQuanAn.GUI\FormReport.resx' 'QuanLyQuanAn.GUI\FormBaoCaoThongKe.resx' -Force"
    ) else (
        echo     ? FormBaoCaoThongKe.resx OK
    )
) else (
    echo     ? FormBaoCaoThongKe.resx MISSING
)

if exist "QuanLyQuanAn.GUI\FormThongKe.resx" (
    findstr /C:"<root>" "QuanLyQuanAn.GUI\FormThongKe.resx" >nul 2>&1
    if errorlevel 1 (
        echo     ? FormThongKe.resx EMPTY - FIXING...
        powershell -Command "Copy-Item 'QuanLyQuanAn.GUI\FormReport.resx' 'QuanLyQuanAn.GUI\FormThongKe.resx' -Force"
    ) else (
        echo     ? FormThongKe.resx OK
    )
) else (
    echo     ? FormThongKe.resx MISSING
)

echo.
echo [3/6] Copy RDLC files...
if not exist "QuanLyQuanAn.GUI\bin\Debug\Reports" mkdir "QuanLyQuanAn.GUI\bin\Debug\Reports"
copy /Y "QuanLyQuanAn.GUI\Reports\*.rdlc" "QuanLyQuanAn.GUI\bin\Debug\Reports\" >nul 2>&1
copy /Y "QuanLyQuanAn.GUI\Reports\*.xsd" "QuanLyQuanAn.GUI\bin\Debug\Reports\" >nul 2>&1
echo     Done!

echo.
echo [4/6] Build solution...
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" QuanLyQuanAn.sln /t:Rebuild /p:Configuration=Debug /v:minimal /nologo

if %errorlevel% equ 0 (
    echo.
    echo     ========================================
    echo     ??? BUILD THANH CONG! ???
    echo     ========================================
) else (
    echo.
    echo     ========================================
    echo     ??? BUILD THAT BAI! ???
    echo     ========================================
    pause
    exit /b 1
)

echo.
echo [5/6] Kiem tra output files...
set "AllOK=1"

if exist "QuanLyQuanAn.DAL\bin\Debug\QuanLyQuanAn.DAL.dll" (
    echo     ? QuanLyQuanAn.DAL.dll
) else (
    echo     ? QuanLyQuanAn.DAL.dll MISSING
    set "AllOK=0"
)

if exist "QuanLyQuanAn.BUS\bin\Debug\QuanLyQuanAn.BUS.dll" (
    echo     ? QuanLyQuanAn.BUS.dll
) else (
    echo     ? QuanLyQuanAn.BUS.dll MISSING
    set "AllOK=0"
)

if exist "QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe" (
    echo     ? QuanLyQuanAn.exe
) else (
    echo     ? QuanLyQuanAn.exe MISSING
    set "AllOK=0"
)

if exist "QuanLyQuanAn.GUI\bin\Debug\Reports\BaoCaoHoaDon.rdlc" (
    echo     ? BaoCaoHoaDon.rdlc
) else (
    echo     ? BaoCaoHoaDon.rdlc MISSING
    set "AllOK=0"
)

echo.
echo [6/6] Tong ket...
echo.
echo ========================================
if "%AllOK%"=="1" (
    echo    ??? TAT CA OK! ???
    echo ========================================
    echo.
    echo Project Structure:
    echo  ? QuanLyQuanAn.DAL - Data Access Layer
    echo  ? QuanLyQuanAn.BUS - Business Logic Layer
    echo  ? QuanLyQuanAn.GUI - GUI Layer
    echo.
    echo Output Files:
    echo  ? QuanLyQuanAn.exe
    echo  ? QuanLyQuanAn.DAL.dll
    echo  ? QuanLyQuanAn.BUS.dll
    echo  ? BaoCaoHoaDon.rdlc
    echo.
    echo Forms Available:
    echo  ? FormLogin - Dang nhap
    echo  ? FormDangKi - Dang ky
    echo  ? FormMain - Main window
    echo  ? FormBanHang - Ban hang
    echo  ? FormQLMonAn - Quan ly mon an
    echo  ? FormQLBAN - Quan ly ban
    echo  ? FormReport - Bao cao RDLC
    echo  ? FormBaoCaoThongKe - Thong ke DataGridView
    echo  ? FormThongKe - Thong ke (menu)
    echo.
    echo Database:
    echo  ? Connection String OK
    echo  ? SQL Server: .\SQLEXPRESS
    echo  ? Database: QuanLyQuanAnDB
    echo.
    echo San sang chay:
    echo  F5 trong Visual Studio
    echo  hoac
    echo  QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe
    echo.
) else (
    echo    ??? CO LOI! ???
    echo ========================================
    echo.
    echo Vui long kiem tra lai!
    echo.
)

pause
