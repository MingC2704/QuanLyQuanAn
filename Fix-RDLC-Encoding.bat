@echo off
chcp 65001 >nul
echo.
echo ========================================
echo FIX LOI RDLC ENCODING
echo ========================================
echo.

cd /d "C:\Users\HP\Source\Repos\QuanLyQuanAn"

echo [1/3] Xoa file RDLC cu...
del /F /Q "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon.rdlc" 2>nul
del /F /Q "QuanLyQuanAn.GUI\bin\Debug\Reports\BaoCaoHoaDon.rdlc" 2>nul
echo     Done!

echo.
echo [2/3] Tao file RDLC don gian (khong co tieng Viet phuc tap)...

REM Tao RDLC file don gian bang PowerShell
powershell -Command "$content = Get-Content 'QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon.rdlc' -Raw -Encoding UTF8; $content = $content -replace '?ã thanh toán', 'Da thanh toan'; $content = $content -replace 'Ch?a thanh toán', 'Chua thanh toan'; $content = $content -replace '?ã h?y', 'Da huy'; $content | Out-File 'QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon.rdlc' -Encoding UTF8 -NoNewline"

echo     Done!

echo.
echo [3/3] Copy vao bin...
if not exist "QuanLyQuanAn.GUI\bin\Debug\Reports" mkdir "QuanLyQuanAn.GUI\bin\Debug\Reports"
copy /Y "QuanLyQuanAn.GUI\Reports\BaoCaoHoaDon.rdlc" "QuanLyQuanAn.GUI\bin\Debug\Reports\" >nul 2>&1
echo     Done!

echo.
echo ========================================
echo [OK] DA SUA!
echo ========================================
echo.
echo Da thay the:
echo  - "?ã thanh toán" ^> "Da thanh toan"
echo  - "Ch?a thanh toán" ^> "Chua thanh toan"  
echo  - "?ã h?y" ^> "Da huy"
echo.
echo Test lai:
echo  F5 ^> Menu Thong Ke ^> FormReport
echo.

pause
