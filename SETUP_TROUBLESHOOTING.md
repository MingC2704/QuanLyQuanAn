# 🐛 SETUP_TROUBLESHOOTING.md - Database Setup Troubleshooting

**File này chứa các giải pháp cho lỗi setup database**

---

## 🔴 ERROR SOLUTIONS

### ❌ Error 1: "LocalDB not found"

**Error Message:**
```
sqllocaldb: The specified LocalDB instance does not exist
```

**Nguyên Nhân:**
- LocalDB chưa được cài đặt
- Visual Studio không có LocalDB component
- SQL Server Express + LocalDB chưa cài

**Giải Pháp:**

**Option 1: Cài Visual Studio với LocalDB**
```
1. Mở Visual Studio Installer
2. Modify Visual Studio
3. Select "Data processing and storage"
4. Check "SQL Server Express LocalDB"
5. Install
```

**Option 2: Cài SQL Server Express**
```
1. Download SQL Server Express từ: 
   https://www.microsoft.com/en-us/sql-server/sql-server-express
2. Chọn LocalDB component
3. Cài đặt
```

**Option 3: Dùng SQL Server khác**
```
Thay (localdb)\MSSQLLocalDB bằng:
- localhost\SQLEXPRESS (SQL Server Express)
- SERVER_NAME\INSTANCE (Custom instance)
- (online database)
```

---

### ❌ Error 2: "Could not open file 'Database\QuanLyQuanAn.sql'"

**Error Message:**
```
Sqlcmd: Error: Could not open file 'Database\QuanLyQuanAn.sql'
```

**Nguyên Nhân:**
- File SQL không tồn tại
- Đường dẫn sai
- Không trong đúng thư mục

**Giải Pháp:**

**Step 1:** Kiểm tra file tồn tại
```bash
dir Database\
# Should show: QuanLyQuanAn.sql
```

**Step 2:** Kiểm tra vị trí
```bash
# Should be in project root:
# C:\Users\hackersike123\Source\Repos\QuanLyQuanAn\
cd C:\Users\hackersike123\Source\Repos\QuanLyQuanAn
dir Database\QuanLyQuanAn.sql
```

**Step 3:** Sử dụng full path
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "C:\Users\hackersike123\Source\Repos\QuanLyQuanAn\Database\QuanLyQuanAn.sql"
```

---

### ❌ Error 3: "Access Denied / Permission"

**Error Message:**
```
Login failed for user 'PC-HACKERSIKE\hackersike123'
Cannot open database requested by login
```

**Nguyên Nhân:**
- Không chạy Command Prompt as Administrator
- Windows login không có quyền
- SQL Server authentication chưa bật

**Giải Pháp:**

**Option 1: Chạy as Administrator**
```bash
1. Right-click Command Prompt
2. Run as Administrator
3. Chạy lại sqlcmd
```

**Option 2: Dùng SQL Authentication**
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -U QuanAnUser -P 123456 -i "Database\QuanLyQuanAn.sql"
```

**Option 3: Kích hoạt Mixed Mode**
```
1. Mở SQL Server Configuration Manager
2. SQL Server 2019 Network Configuration
3. Protocols for MSSQLLocalDB
4. Enable: Named Pipes, Shared Memory
5. Restart SQL Server
```

---

### ❌ Error 4: "Database already exists"

**Error Message:**
```
Database QuanLyQuanAn already exists
```

**Nguyên Nhân:**
- Database đã tồn tại từ lần trước
- Script chạy lần 2

**Giải Pháp:**

**Option 1: Script tự động xóa (Recommended)**
```
Script đã có phần xóa tự động:
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'QuanLyQuanAn')
BEGIN
    ALTER DATABASE QuanLyQuanAn SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyQuanAn;
END
```

**Option 2: Manual xóa**
```sql
USE master
GO
DROP DATABASE QuanLyQuanAn
GO
```

**Option 3: Rename database**
```sql
USE master
GO
ALTER DATABASE QuanLyQuanAn SET OFFLINE WITH ROLLBACK IMMEDIATE
EXEC sp_renamedb 'QuanLyQuanAn', 'QuanLyQuanAn_Backup'
GO
```

---

### ❌ Error 5: "Connection Timeout"

**Error Message:**
```
Timeout expired. The timeout period elapsed before obtaining a connection
```

**Nguyên Nhân:**
- LocalDB không chạy
- Connection string sai
- Firewall chặn
- Server không phản hồi

**Giải Pháp:**

**Step 1: Kiểm tra LocalDB chạy**
```bash
sqllocaldb info
# Result: MSSQLLocalDB
```

**Step 2: Khởi động LocalDB**
```bash
sqllocaldb start MSSQLLocalDB
# Success: LocalDB instance 'MSSQLLocalDB' started.
```

**Step 3: Kiểm tra connection string**
```csharp
// Sai:
"Server=localhost;Database=QuanLyQuanAn;"

// Đúng:
"Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;Trusted_Connection=true;"
```

**Step 4: Firewall**
```
1. Windows Defender Firewall
2. Allow an app through firewall
3. Find SQL Server
4. Check Private/Public
```

---

### ❌ Error 6: "Invalid object name 'Ban'"

**Error Message:**
```
Msg 208, Level 16, State 1: Invalid object name 'Ban'
```

**Nguyên Nhân:**
- Database chưa được tạo
- Table chưa được tạo
- Sai database name
- Script không chạy hoàn chỉnh

**Giải Pháp:**

**Step 1:** Verify database tồn tại
```sql
SELECT name FROM sys.databases WHERE name='QuanLyQuanAn'
-- Should return: QuanLyQuanAn
```

**Step 2:** Verify table tồn tại
```sql
USE QuanLyQuanAn
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES
-- Should show: Ban, MonAn, HoaDon, etc.
```

**Step 3:** Chọn đúng database
```sql
USE QuanLyQuanAn
GO
SELECT * FROM Ban
```

**Step 4:** Re-run script**
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"
```

---

### ❌ Error 7: "Violation of PRIMARY KEY constraint"

**Error Message:**
```
Msg 2627, Level 14, State 1: Violation of PRIMARY KEY constraint
```

**Nguyên Nhân:**
- Data bị duplicate
- Script chạy 2 lần
- Data từ lần trước còn lại

**Giải Pháp:**

**Option 1: Xóa data cũ**
```sql
USE QuanLyQuanAn
TRUNCATE TABLE ChiTietHoaDon
TRUNCATE TABLE HoaDon
TRUNCATE TABLE Ban
-- ... truncate tất cả tables
```

**Option 2: Drop & recreate**
```sql
USE master
DROP DATABASE QuanLyQuanAn
GO
-- Run full script again
```

**Option 3: Reset identity**
```sql
USE QuanLyQuanAn
DBCC CHECKIDENT (Ban, RESEED, 0)
DBCC CHECKIDENT (MonAn, RESEED, 0)
-- ... for all tables
```

---

### ❌ Error 8: "Trigger already exists"

**Error Message:**
```
There is already an object named 'TRG_ChiTietHoaDon_TinhThanhTien' in the database
```

**Nguyên Nhân:**
- Trigger đã tồn tại
- Script chạy lần 2

**Giải Pháp:**

**Option 1: Drop trigger trước**
```sql
DROP TRIGGER IF EXISTS TRG_ChiTietHoaDon_TinhThanhTien
DROP TRIGGER IF EXISTS TRG_ChiTietHoaDon_CapNhatHoaDon
DROP TRIGGER IF EXISTS TRG_HoaDon_CapNhatThanhTien
GO
-- Then run script again
```

**Option 2: Script sử dụng DROP IF EXISTS**
```sql
-- Modern SQL Server (2016+) tự động handle
DROP TRIGGER IF EXISTS TRG_ChiTietHoaDon_TinhThanhTien
GO
CREATE TRIGGER TRG_ChiTietHoaDon_TinhThanhTien
...
```

---

### ❌ Error 9: "Incorrect syntax"

**Error Message:**
```
Msg 102, Level 15, State 1: Incorrect syntax near 'GO'
```

**Nguyên Nhân:**
- SQL syntax lỗi
- Missing semicolon
- GO statement sai chỗ
- Encoding sai (Vietnamese characters)

**Giải Pháp:**

**Step 1:** Kiểm tra encoding
```
File → Save with Encoding
Select: UTF-8 with BOM
```

**Step 2:** Kiểm tra GO statement
```sql
-- GO phải on separate line
SELECT * FROM Ban
GO

-- NOT:
SELECT * FROM Ban GO
```

**Step 3:** Chạy line by line
```
1. Mở SQL script từ file
2. Select lines 1-50
3. Execute
4. Select lines 51-100
... etc
```

---

## ✅ Verification Checklist

Sau khi setup, verify:

```bash
# 1. Database tồn tại
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "SELECT name FROM sys.databases WHERE name='QuanLyQuanAn'"

# 2. 8 bảng tồn tại
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d QuanLyQuanAn -Q "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE'"
# Expected: 8

# 3. 3 triggers tồn tại
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d QuanLyQuanAn -Q "SELECT COUNT(*) FROM sys.triggers WHERE type='TR'"
# Expected: 3

# 4. Dữ liệu được insert
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d QuanLyQuanAn -Q "SELECT COUNT(*) FROM Ban"
# Expected: 10
```

---

## 🔧 Advanced Troubleshooting

### Check SQL Server Version
```sql
SELECT @@VERSION
```

### List all databases
```sql
SELECT name FROM sys.databases ORDER BY name
```

### Get database info
```sql
USE QuanLyQuanAn
EXEC sp_helpdb
```

### Check table structure
```sql
USE QuanLyQuanAn
EXEC sp_columns Ban
```

### Check triggers
```sql
USE QuanLyQuanAn
SELECT * FROM sys.triggers WHERE type = 'TR'
```

### Check constraints
```sql
USE QuanLyQuanAn
SELECT * FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
```

### Reset database
```sql
-- Xóa tất cả data nhưng giữ schema
USE QuanLyQuanAn
EXEC sp_MSForEachTable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'
EXEC sp_MSForEachTable 'DELETE FROM ?'
EXEC sp_MSForEachTable 'ALTER TABLE ? CHECK CONSTRAINT ALL'
EXEC sp_MSForEachTable 'DBCC CHECKIDENT (?, RESEED, 0)'
```

---

## 📞 Support Resources

- **SQL Server Docs:** https://docs.microsoft.com/sql/
- **LocalDB Docs:** https://docs.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb
- **GitHub Issues:** https://github.com/MingC2704/QuanLyQuanAn/issues

---

## 🎯 If All Else Fails

```bash
# Option 1: Fresh start (delete and recreate)
sqllocaldb stop MSSQLLocalDB
sqllocaldb delete MSSQLLocalDB
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
# Then run script again

# Option 2: Use different database
# Create new database with different name
# Update connection string
# Run script

# Option 3: Use Azure SQL Database (Cloud)
# Free tier available
# Full compatibility
# No local setup needed
```

---

**Last Updated:** 2024
**Need Help?** Check SETUP_AUTOMATIC.md or SETUP_MANUAL.md
