@echo off
REM =====================================================
REM SCRIPT CHAN DOAN SQL SERVER
REM =====================================================

echo ========================================
echo CHAN DOAN HE THONG SQL SERVER
echo ========================================
echo.

REM Kiem tra Windows version
echo [1] Thong tin he thong:
echo    OS: %OS%
ver
echo.

REM Kiem tra sqlcmd co ton tai khong
echo [2] Kiem tra cong cu sqlcmd:
where sqlcmd >nul 2>&1
if %errorlevel% equ 0 (
    echo    [OK] sqlcmd da duoc cai dat
    sqlcmd -?
) else (
    echo    [X] sqlcmd KHONG duoc cai dat
    echo    => Can cai dat SQL Server Command Line Tools
    echo.
    goto :check_services
)

echo.

:check_services
echo [3] Kiem tra cac SQL Server Services:
echo.

REM SQL Server
echo    - SQL Server (MSSQLSERVER):
sc query MSSQLSERVER >nul 2>&1
if %errorlevel% equ 0 (
    sc query MSSQLSERVER | find "STATE"
) else (
    echo      [X] Khong tim thay service
)

REM SQL Server Express
echo    - SQL Server Express (MSSQL$SQLEXPRESS):
sc query "MSSQL$SQLEXPRESS" >nul 2>&1
if %errorlevel% equ 0 (
    sc query "MSSQL$SQLEXPRESS" | find "STATE"
) else (
    echo      [X] Khong tim thay service
)

REM SQL Server Browser
echo    - SQL Server Browser:
sc query "SQLBrowser" >nul 2>&1
if %errorlevel% equ 0 (
    sc query "SQLBrowser" | find "STATE"
) else (
    echo      [X] Khong tim thay service
)

echo.

REM Kiem tra LocalDB
echo [4] Kiem tra SQL Server LocalDB:
where sqllocaldb >nul 2>&1
if %errorlevel% equ 0 (
    echo    [OK] LocalDB da duoc cai dat
    echo.
    echo    Danh sach cac instance:
    sqllocaldb info
    echo.
    echo    Chi tiet instance MSSQLLocalDB:
    sqllocaldb info MSSQLLocalDB
) else (
    echo    [X] LocalDB KHONG duoc cai dat
)

echo.

REM Kiem tra ket noi
echo [5] Thu ket noi den cac SQL Server:
echo.

echo    a) LocalDB:
sqllocaldb start MSSQLLocalDB >nul 2>&1
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "SELECT @@VERSION" -b >nul 2>&1
if %errorlevel% equ 0 (
    echo       [OK] Ket noi thanh cong!
    sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "SELECT @@VERSION"
    set "WORKING_SERVER=(localdb)\MSSQLLocalDB"
) else (
    echo       [X] Khong the ket noi
)

echo.
echo    b) SQL Server Express:
sqlcmd -S ".\SQLEXPRESS" -E -Q "SELECT @@VERSION" -b >nul 2>&1
if %errorlevel% equ 0 (
    echo       [OK] Ket noi thanh cong!
    sqlcmd -S ".\SQLEXPRESS" -E -Q "SELECT @@VERSION"
    if not defined WORKING_SERVER set "WORKING_SERVER=.\SQLEXPRESS"
) else (
    echo       [X] Khong the ket noi
)

echo.
echo    c) SQL Server:
sqlcmd -S "." -E -Q "SELECT @@VERSION" -b >nul 2>&1
if %errorlevel% equ 0 (
    echo       [OK] Ket noi thanh cong!
    sqlcmd -S "." -E -Q "SELECT @@VERSION"
    if not defined WORKING_SERVER set "WORKING_SERVER=."
) else (
    echo       [X] Khong the ket noi
)

echo.
echo ========================================
echo KET LUAN
echo ========================================

if defined WORKING_SERVER (
    echo [OK] TIM THAY SQL SERVER CO THE SU DUNG!
    echo.
    echo Server: %WORKING_SERVER%
    echo.
    echo Ban co muon tao database ngay bay gio? (Y/N):
    set /p answer=
    if /i "%answer%"=="Y" (
        echo.
        echo Dang tao database...
        sqlcmd -S "%WORKING_SERVER%" -E -i "Database_QuanLyQuanAn.sql"
        if %errorlevel% equ 0 (
            echo.
            echo [OK] TAO DATABASE THANH CONG!
            echo.
            echo Connection string can dung:
            echo Data Source=%WORKING_SERVER%;Initial Catalog=QuanLyQuanAn;Integrated Security=True
        ) else (
            echo.
            echo [X] LOI KHI TAO DATABASE
            echo Vui long kiem tra file log ben tren
        )
    )
) else (
    echo [X] KHONG TIM THAY SQL SERVER NAO HOAT DONG!
    echo.
    echo HUONG DAN CAI DAT:
    echo.
    echo OPTION 1 - LocalDB (Khuyen nghi - nhe nhat):
    echo   1. Tai SQL Server Express tu:
    echo      https://www.microsoft.com/sql-server/sql-server-downloads
    echo   2. Chon "Download now" ben duoi "Express"
    echo   3. Chon loai cai dat "Custom"
    echo   4. Trong Features, chon "LocalDB"
    echo.
    echo OPTION 2 - SQL Server Express (Day du):
    echo   1. Tai SQL Server Express tu link tren
    echo   2. Chon loai cai dat "Basic" hoac "Custom"
    echo   3. Lam theo huong dan de cai dat
    echo   4. Chon "Mixed Mode" cho authentication
    echo.
    echo OPTION 3 - SQL Server Developer (Mien phi):
    echo   1. Tai SQL Server Developer Edition
    echo   2. Cai dat voi cac tuy chon mac dinh
    echo.
    echo SAU KHI CAI DAT:
    echo   - Chay lai script nay de kiem tra
    echo   - Hoac chay Setup-Database-Simple.bat
)

echo.
echo ========================================
echo CHI TIET KY THUAT
echo ========================================
echo User hien tai: %USERNAME%
echo Computer name: %COMPUTERNAME%
echo Path: %PATH%
echo.

echo Ban co muon xem danh sach tat ca SQL Server services? (Y/N):
set /p answer2=
if /i "%answer2%"=="Y" (
    echo.
    sc query type= service state= all | find "SQL"
)

echo.
pause
