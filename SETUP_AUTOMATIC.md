# 🤖 SETUP_AUTOMATIC.md - Automated Database Setup

**File này chứa hướng dẫn setup database tự động bằng batch script**

---

## ⚡ Quick Automatic Setup

### Cách 1: Chạy Batch Script (Windows)

**Bước 1:** Mở Command Prompt (Administrator)

**Bước 2:** Điều hướng đến thư mục dự án
```batch
cd C:\Users\hackersike123\Source\Repos\QuanLyQuanAn
```

**Bước 3:** Chạy setup
```batch
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"
```

**Bước 4:** Kết quả thành công
```
✅ [PART 1] Tạo 7 bảng thành công
✅ [PART 2] Tạo 3 triggers thành công
✅ [PART 3] Insert dữ liệu mẫu thành công
✅ [PART 4] Cấp quyền thành công
```

---

## 📋 Batch Script Content

Nếu muốn tạo batch file tự động:

### File: `SetupDatabase.bat`

```batch
@echo off
chcp 65001 >nul
echo ========================================
echo SETUP DATABASE QUAN LY QUAN AN
echo ========================================
echo.

echo [1/3] Checking LocalDB...
sqllocaldb info MSSQLLocalDB >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: LocalDB not installed!
    echo Install Visual Studio with LocalDB
    pause
    exit /b 1
)
echo OK: LocalDB found

echo.
echo [2/3] Starting LocalDB...
sqllocaldb start MSSQLLocalDB >nul 2>&1
if %errorlevel% neq 0 (
    echo WARNING: LocalDB already running
) else (
    echo OK: LocalDB started
)

echo.
echo [3/3] Creating database...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"
if %errorlevel% neq 0 (
    echo ERROR: Database creation failed!
    pause
    exit /b 1
)

echo.
echo ========================================
echo SUCCESS: Database setup complete!
echo ========================================
echo.
pause
```

### Cách sử dụng:
```bash
# Save as: SetupDatabase.bat (in project root)
# Then run:
SetupDatabase.bat
```

---

## 🔧 Connection Strings

Sau khi setup, cập nhật trong `QuanLyQuanAn.GUI/App.config`:

### Option 1: Windows Authentication
```xml
<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;Trusted_Connection=true;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### Option 2: SQL Authentication
```xml
<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;User Id=QuanAnUser;Password=123456;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

---

## ✅ Verification

Kiểm tra setup thành công:

```bash
# Connect to database
sqlcmd -S "(localdb)\MSSQLLocalDB" -U QuanAnUser -P 123456

# In query window:
> USE QuanLyQuanAn
> SELECT COUNT(*) FROM Ban
> GO
```

Expected output: `10` (10 bàn được tạo)

---

## 🐛 Troubleshooting

### ❌ Error: "LocalDB not found"
```bash
# Install LocalDB via Visual Studio Installer
# Or download SQL Server Express + LocalDB
```

### ❌ Error: "Access denied"
```bash
# Run Command Prompt as Administrator
# Or use different authentication method
```

### ❌ Error: "Database already exists"
```bash
# Script tự động xóa DB cũ
# Hoặc manual:
sqlcmd -S "(localdb)\MSSQLLocalDB" -E
> USE master
> DROP DATABASE QuanLyQuanAn
> GO
```

---

## 📞 SQL Commands Reference

```bash
# List all LocalDB instances
sqllocaldb info

# Start LocalDB
sqllocaldb start MSSQLLocalDB

# Stop LocalDB
sqllocaldb stop MSSQLLocalDB

# Delete LocalDB instance
sqllocaldb delete MSSQLLocalDB

# Run SQL script
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"

# Interactive query
sqlcmd -S "(localdb)\MSSQLLocalDB" -E
```

---

## 🎯 Next Steps

1. ✅ Run setup script
2. ✅ Verify connection
3. ✅ Update App.config connection string
4. ✅ Build project: `msbuild QuanLyQuanAn.sln /t:Build`
5. ✅ Run app: `QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe`
