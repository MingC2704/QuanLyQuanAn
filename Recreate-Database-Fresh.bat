@echo off
chcp 65001 >nul
echo.
echo ========================================
echo TAO LAI DATABASE HOAN TOAN MOI
echo ========================================
echo.

set "SERVER=LAPTOP-9LR265B7\SQLEXPRESS01"

echo Server: %SERVER%
echo.
echo Script nay se:
echo  1. XOA database cu (neu co)
echo  2. TAO database moi hoan toan
echo  3. TAO tat ca bang, trigger, stored procedures
echo  4. INSERT du lieu mau
echo  5. FIX encoding va constraints
echo  6. TEST ket noi
echo.
echo CANH BAO: Database cu se bi XOA HOAN TOAN!
echo.
echo Ban co chac chan muon tiep tuc? (Y/N):
set /p confirm=
if /i not "%confirm%"=="Y" (
    echo Huy bo!
    pause
    exit /b 0
)

echo.
echo ========================================
echo BUOC 1: Xoa database cu
echo ========================================
sqlcmd -S "%SERVER%" -E -Q "IF EXISTS (SELECT name FROM sys.databases WHERE name = 'QuanLyQuanAn') BEGIN ALTER DATABASE QuanLyQuanAn SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE QuanLyQuanAn; END"

if %errorlevel% equ 0 (
    echo [OK] Da xoa database cu
) else (
    echo [INFO] Khong co database cu hoac da xoa roi
)

echo.
echo ========================================
echo BUOC 2: Tao database moi
echo ========================================
sqlcmd -S "%SERVER%" -E -i "Database_QuanLyQuanAn.sql" -o "create-db.log"

if %errorlevel% neq 0 (
    echo [X] Loi khi tao database!
    echo Chi tiet xem trong: create-db.log
    type create-db.log
    pause
    exit /b 1
)

echo [OK] Da tao database thanh cong

echo.
echo ========================================
echo BUOC 3: Fix encoding va constraints
echo ========================================
sqlcmd -S "%SERVER%" -E -i "Fix-QuestionMark-Final.sql" -o "fix-encoding.log"

if %errorlevel% neq 0 (
    echo [!] Co loi khi fix encoding
    echo Chi tiet xem trong: fix-encoding.log
) else (
    echo [OK] Da fix encoding thanh cong
)

echo.
echo ========================================
echo BUOC 4: Kiem tra ket noi
echo ========================================

REM Kiem tra so bang
sqlcmd -S "%SERVER%" -E -d "QuanLyQuanAn" -Q "SELECT COUNT(*) AS SoBang FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE'" -h -1 > temp.txt
set /p count=<temp.txt
del temp.txt

echo So bang: %count%

if "%count%"=="7" (
    echo [OK] Database co du 7 bang
) else (
    echo [!] Database chi co %count% bang (phai la 7)
)

REM Kiem tra so user
sqlcmd -S "%SERVER%" -E -d "QuanLyQuanAn" -Q "SELECT COUNT(*) FROM Users" -h -1 > temp.txt
set /p users=<temp.txt
del temp.txt

echo So users: %users%

if "%users%"=="3" (
    echo [OK] Co 3 users mac dinh
) else (
    echo [!] Chi co %users% users
)

echo.
echo ========================================
echo KET QUA
echo ========================================
echo.
echo Database: QuanLyQuanAn
echo Server: %SERVER%
echo So bang: %count%
echo So users: %users%
echo.
echo Connection string:
echo Data Source=%SERVER%;Initial Catalog=QuanLyQuanAn;Integrated Security=True
echo.
echo TAI KHOAN MAC DINH:
echo  - Admin:     admin / admin
echo  - Quan Ly:   quanly / quanly123
echo  - Nhan Vien: nhanvien1 / nhanvien123
echo.
echo ========================================
echo BUOC TIEP THEO:
echo ========================================
echo  1. Mo Visual Studio
echo  2. Kiem tra App.config connection string
echo  3. Rebuild Solution (Ctrl + Shift + B)
echo  4. Chay ung dung (F5)
echo  5. Dang nhap: admin / admin
echo.
echo Logs:
echo  - create-db.log: Log tao database
echo  - fix-encoding.log: Log fix encoding
echo.

pause
