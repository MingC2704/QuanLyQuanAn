@echo off
REM =====================================================
REM Simple Database Creation Script
REM Version: 2.0 - Improved error handling
REM =====================================================

echo ========================================
echo TAO DATABASE QuanLyQuanAn
echo ========================================
echo.

REM Kiem tra file SQL co ton tai
if not exist "Database_QuanLyQuanAn.sql" (
    echo [X] ERROR: Khong tim thay file Database_QuanLyQuanAn.sql
    echo.
    echo Vui long chay script nay trong thu muc chua file SQL.
    echo.
    pause
    exit /b 1
)

REM Kiem tra sqlcmd co ton tai
where sqlcmd >nul 2>&1
if %errorlevel% neq 0 (
    echo [X] ERROR: sqlcmd khong duoc cai dat!
    echo.
    echo Ly do: Ban chua cai dat SQL Server hoac SQL Server Command Line Tools
    echo.
    echo GIAI PHAP:
    echo   1. Cai dat SQL Server LocalDB (khuyen nghi - nhe nhat)
    echo   2. Tai tu: https://go.microsoft.com/fwlink/?linkid=866658
    echo   3. Hoac xem huong dan chi tiet: HUONG_DAN_CAI_SQL_SERVER.md
    echo.
    echo Ban co muon chay script chan doan khong? (Y/N):
    set /p answer=
    if /i "%answer%"=="Y" (
        if exist "Diagnose-SqlServer.bat" (
            call Diagnose-SqlServer.bat
        ) else (
            echo Khong tim thay Diagnose-SqlServer.bat
        )
    )
    pause
    exit /b 1
)

echo [1] Dang kiem tra cac SQL Server...
echo.

set "SERVER_FOUND="
set "SERVER_TYPE="

REM Thu LocalDB truoc (uu tien)
echo    Checking LocalDB...
sqllocaldb start MSSQLLocalDB >nul 2>&1
timeout /t 2 /nobreak >nul
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "SELECT 1" -b >nul 2>&1
if %errorlevel% equ 0 (
    echo    [OK] LocalDB hoat dong
    set "SERVER_FOUND=(localdb)\MSSQLLocalDB"
    set "SERVER_TYPE=LocalDB"
    goto :create_db
) else (
    echo    [ ] LocalDB khong hoat dong
)

REM Thu SQL Server Express
echo    Checking SQL Server Express...
sqlcmd -S ".\SQLEXPRESS" -E -Q "SELECT 1" -b >nul 2>&1
if %errorlevel% equ 0 (
    echo    [OK] SQL Server Express hoat dong
    set "SERVER_FOUND=.\SQLEXPRESS"
    set "SERVER_TYPE=SQL Server Express"
    goto :create_db
) else (
    echo    [ ] SQL Server Express khong hoat dong
)

REM Thu SQL Server mac dinh
echo    Checking SQL Server...
sqlcmd -S "." -E -Q "SELECT 1" -b >nul 2>&1
if %errorlevel% equ 0 (
    echo    [OK] SQL Server hoat dong
    set "SERVER_FOUND=."
    set "SERVER_TYPE=SQL Server"
    goto :create_db
) else (
    echo    [ ] SQL Server khong hoat dong
)

REM Khong tim thay server nao
echo.
echo ========================================
echo [X] KHONG TIM THAY SQL SERVER NAO!
echo ========================================
echo.
echo Vui long cai dat mot trong cac phien ban:
echo   1. LocalDB (khuyen nghi - 50MB)
echo   2. SQL Server Express (300MB)
echo   3. SQL Server Developer (2GB)
echo.
echo CHI TIET:
echo   - Xem file: HUONG_DAN_CAI_SQL_SERVER.md
echo   - Hoac truy cap: https://www.microsoft.com/sql-server/sql-server-downloads
echo.
echo Ban co muon:
echo   [1] Mo trang tai SQL Server
echo   [2] Chay script chan doan
echo   [3] Thoat
echo.
set /p choice=Chon (1/2/3): 
if "%choice%"=="1" start https://www.microsoft.com/sql-server/sql-server-downloads
if "%choice%"=="2" (
    if exist "Diagnose-SqlServer.bat" (
        call Diagnose-SqlServer.bat
    )
)
pause
exit /b 1

:create_db
echo.
echo ========================================
echo [2] TAO DATABASE
echo ========================================
echo.
echo Server type: %SERVER_TYPE%
echo Server name: %SERVER_FOUND%
echo.
echo Dang tao database QuanLyQuanAn...
echo (Co the mat 10-30 giay, vui long doi...)
echo.

REM Tao database
sqlcmd -S "%SERVER_FOUND%" -E -i "Database_QuanLyQuanAn.sql" -o "database_creation.log" 2>&1
if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo [OK] TAO DATABASE THANH CONG!
    echo ========================================
    echo.
    echo Database: QuanLyQuanAn
    echo Server: %SERVER_FOUND%
    echo Type: %SERVER_TYPE%
    echo.
    echo CONNECTION STRING CAN DUNG:
    echo ----------------------------------------
    echo Data Source=%SERVER_FOUND%;Initial Catalog=QuanLyQuanAn;Integrated Security=True
    echo ----------------------------------------
    echo.
    echo BUOC TIEP THEO:
    echo   1. Mo file: QuanLyQuanAn.GUI\App.config
    echo   2. Cap nhat connection string nhu tren
    echo   3. Chay ung dung
    echo   4. Dang nhap: admin / admin
    echo.
    
    REM Hoi co muon tu dong mo App.config
    echo Ban co muon mo App.config ngay khong? (Y/N):
    set /p open_config=
    if /i "%open_config%"=="Y" (
        if exist "QuanLyQuanAn.GUI\App.config" (
            notepad "QuanLyQuanAn.GUI\App.config"
        )
    )
    
    REM Hoi co muon copy connection string
    echo.
    echo Connection string da duoc copy vao clipboard!
    echo Data Source=%SERVER_FOUND%;Initial Catalog=QuanLyQuanAn;Integrated Security=True | clip
    
) else (
    echo.
    echo ========================================
    echo [X] LOI KHI TAO DATABASE!
    echo ========================================
    echo.
    echo Da xay ra loi khi tao database.
    echo Chi tiet loi da duoc luu vao: database_creation.log
    echo.
    echo CAC NGUYEN NHAN THUONG GAP:
    echo   1. Quyen truy cap SQL Server khong du
    echo   2. Database da ton tai (chay Drop-And-Recreate-Database.sql)
    echo   3. Loi cu phap trong script SQL
    echo.
    echo Ban co muon xem log file khong? (Y/N):
    set /p view_log=
    if /i "%view_log%"=="Y" (
        if exist "database_creation.log" (
            type database_creation.log
            echo.
            echo.
        )
    )
    
    echo.
    echo GIAI PHAP:
    echo   1. Chay cmd/PowerShell AS ADMINISTRATOR
    echo   2. Thu lai script nay
    echo   3. Hoac su dung SSMS de chay script SQL
    echo.
)

echo ========================================
echo THONG TIN THEM
echo ========================================
echo.
echo Cac tai khoan mac dinh:
echo   - Admin:     admin / admin
echo   - Quan Ly:   quanly / quanly123
echo   - Nhan Vien: nhanvien1 / nhanvien123
echo.
echo Cac bang da tao:
echo   - Users (tai khoan)
echo   - DanhMuc (danh muc mon an)
echo   - MonAn (mon an)
echo   - Ban (ban an)
echo   - HoaDon (hoa don)
echo   - ChiTietHoaDon (chi tiet hoa don)
echo   - KhachHang (khach hang)
echo.

:end
echo.
pause
