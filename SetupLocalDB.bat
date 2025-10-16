@echo off
chcp 65001 >nul
echo ========================================
echo  SETUP LOCALDB CHO QUẢN LÝ QUÁN ĂN
echo ========================================
echo.

echo [1/4] Kiểm tra LocalDB...
sqllocaldb info MSSQLLocalDB >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ LocalDB chưa được cài đặt!
    echo 💡 Hãy cài Visual Studio hoặc SQL Server Express với LocalDB
    pause
    exit /b 1
)
echo ✅ LocalDB đã được cài đặt

echo.
echo [2/4] Khởi động LocalDB...
sqllocaldb start MSSQLLocalDB
if %errorlevel% neq 0 (
    echo ⚠️ LocalDB đã đang chạy hoặc có lỗi
) else (
    echo ✅ LocalDB đã khởi động
)

echo.
echo [3/4] Tạo database từ script...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\CreateDatabase.sql"
if %errorlevel% neq 0 (
    echo ❌ Lỗi khi tạo database!
    echo 💡 Kiểm tra file Database\CreateDatabase.sql có tồn tại không
    pause
    exit /b 1
)
echo ✅ Database đã được tạo

echo.
echo [4/4] Cấp quyền truy cập...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\GrantPermissions.sql"
if %errorlevel% neq 0 (
    echo ⚠️ Không thể chạy script cấp quyền (có thể đã được cấp)
) else (
    echo ✅ Đã cấp quyền truy cập
)

echo.
echo ========================================
echo  ✅ SETUP HOÀN TẤT!
echo ========================================
echo.
echo Bây giờ bạn có thể:
echo 1. Mở Visual Studio
echo 2. Build Solution (Ctrl+Shift+B)
echo 3. Chạy ứng dụng (F5)
echo.
echo Hoặc kiểm tra database trong SSMS:
echo Server: (localdb)\MSSQLLocalDB
echo Database: QuanLyQuanAn
echo.
pause
