@echo off
chcp 65001 >nul
echo ========================================
echo KIEM TRA VA TAO DATABASE QuanLyQuanAn
echo ========================================
echo.

echo [1] Dang kiem tra SQL Server...

REM Kiem tra SQL Server dang chay
sc query MSSQLSERVER | find "RUNNING" >nul
if %errorlevel% equ 0 (
    echo - SQL Server dang chay
    set "SERVER=."
    goto :create_db
)

REM Kiem tra SQL Server Express
sc query "MSSQL$SQLEXPRESS" | find "RUNNING" >nul
if %errorlevel% equ 0 (
    echo - SQL Server Express dang chay
    set "SERVER=.\SQLEXPRESS"
    goto :create_db
)

REM Kiem tra LocalDB
where sqllocaldb >nul 2>&1
if %errorlevel% equ 0 (
    echo - SQL Server LocalDB co san
    echo [2] Dang khoi dong LocalDB...
    sqllocaldb start MSSQLLocalDB
    if %errorlevel% equ 0 (
        echo - LocalDB da khoi dong
        set "SERVER=(localdb)\MSSQLLocalDB"
        goto :create_db
    )
)

echo X KHONG TIM THAY SQL SERVER!
echo.
echo Vui long cai dat mot trong cac phien ban:
echo   - SQL Server
echo   - SQL Server Express
echo   - SQL Server LocalDB (khuyen nghi)
echo.
pause
exit /b 1

:create_db
echo.
echo [3] Dang tao database voi server: %SERVER%
echo.

REM Chay script SQL
sqlcmd -S "%SERVER%" -E -i "Database_QuanLyQuanAn.sql"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo - TAO DATABASE THANH CONG!
    echo ========================================
    echo.
    echo Database: QuanLyQuanAn
    echo Server: %SERVER%
    echo.
    echo BUOC TIEP THEO:
    echo 1. Mo file App.config trong thu muc QuanLyQuanAn.GUI
    echo 2. Kiem tra connection string phu hop voi server: %SERVER%
    echo 3. Chay ung dung va dang nhap voi:
    echo    - Tai khoan: admin
    echo    - Mat khau: admin
    echo.
) else (
    echo.
    echo X LOI KHI TAO DATABASE!
    echo.
    echo Co the do:
    echo   - File Database_QuanLyQuanAn.sql khong ton tai
    echo   - Quyen truy cap SQL Server khong du
    echo   - Loi cu phap trong script SQL
    echo.
    echo Vui long kiem tra lai va thu lai.
)

echo.
pause
