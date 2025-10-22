@echo off
chcp 65001 >nul
echo.
echo ========================================
echo COPY RDLC FILES TO OUTPUT
echo ========================================
echo.

cd /d "C:\Users\HP\Source\Repos\QuanLyQuanAn"

echo [1/3] Tao thu muc Reports trong bin...
if not exist "QuanLyQuanAn.GUI\bin\Debug\Reports" mkdir "QuanLyQuanAn.GUI\bin\Debug\Reports"
if not exist "QuanLyQuanAn.GUI\bin\Release\Reports" mkdir "QuanLyQuanAn.GUI\bin\Release\Reports"
echo     Done!

echo.
echo [2/3] Copy file RDLC...
copy /Y "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon.rdlc" "QuanLyQuanAn.GUI\bin\Debug\Reports\" >nul 2>&1
copy /Y "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon.rdlc" "QuanLyQuanAn.GUI\bin\Release\Reports\" >nul 2>&1
copy /Y "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDonDataSet.xsd" "QuanLyQuanAn.GUI\bin\Debug\Reports\" >nul 2>&1
copy /Y "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDonDataSet.xsd" "QuanLyQuanAn.GUI\bin\Release\Reports\" >nul 2>&1
echo     Done!

echo.
echo [3/3] Kiem tra...
if exist "QuanLyQuanAn.GUI\bin\Debug\Reports\BaoCaoHoaDon.rdlc" (
    echo     ? BaoCaoHoaDon.rdlc OK
) else (
    echo     ? BaoCaoHoaDon.rdlc MISSING
)

if exist "QuanLyQuanAn.GUI\bin\Debug\Reports\BaoCaoHoaDonDataSet.xsd" (
    echo     ? BaoCaoHoaDonDataSet.xsd OK
) else (
    echo     ? BaoCaoHoaDonDataSet.xsd MISSING
)

echo.
echo ========================================
echo [OK] HOAN THANH!
echo ========================================
echo.
echo File RDLC da duoc copy vao:
echo  - bin\Debug\Reports\
echo  - bin\Release\Reports\
echo.
echo Ban co the chay app va test FormReport!
echo.

pause
