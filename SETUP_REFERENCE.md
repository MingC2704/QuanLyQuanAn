# 📝 SETUP_REFERENCE.md - Quick Reference Guide

**File này chứa các command và info cần thiết**

---

## ⚡ Quick Commands

### Start LocalDB
```bash
sqllocaldb start MSSQLLocalDB
```

### Stop LocalDB
```bash
sqllocaldb stop MSSQLLocalDB
```

### Create Database
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"
```

### Query Database
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d QuanLyQuanAn
# Then type SQL and GO
```

### List LocalDB Instances
```bash
sqllocaldb info
```

### Delete LocalDB
```bash
sqllocaldb delete MSSQLLocalDB
```

---

## 🔗 Connection Strings

### Windows Authentication (Recommended)
```
Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;Trusted_Connection=true;
```

### SQL Server Authentication
```
Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;User Id=QuanAnUser;Password=123456;
```

### SQL Server Express
```
Server=localhost\SQLEXPRESS;Database=QuanLyQuanAn;Trusted_Connection=true;
```

### Custom Server
```
Server=SERVERNAME\INSTANCE;Database=QuanLyQuanAn;User Id=sa;Password=password;
```

---

## 📊 Database Tables

| Table | Purpose | Records |
|-------|---------|---------|
| Users | Tài khoản | 3 |
| DanhMuc | Danh mục | 4 |
| MonAn | Món ăn | 16 |
| Ban | Bàn ăn | 10 |
| KhachHang | Khách + Tích điểm | 4 |
| HoaDon | Hóa đơn | 0 |
| ChiTietHoaDon | Chi tiết HD | 0 |
| LichSuDiem | Lịch sử điểm | 0 |

---

## 👤 Default Users

| Username | Password | Role |
|----------|----------|------|
| admin | admin | Admin |
| quanly | quanly123 | QuanLy |
| nhanvien1 | nhanvien123 | NhanVien |

---

## 🚀 Quick Setup Steps

1. **Start LocalDB**
   ```bash
   sqllocaldb start MSSQLLocalDB
   ```

2. **Create Database**
   ```bash
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"
   ```

3. **Update Connection String** (App.config)
   ```xml
   Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;Trusted_Connection=true;
   ```

4. **Build Project**
   ```bash
   msbuild QuanLyQuanAn.sln /t:Build
   ```

5. **Run Application**
   ```bash
   QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe
   ```

---

## 🔍 Verify Installation

```bash
# Check LocalDB running
sqllocaldb info MSSQLLocalDB

# Check database exists
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "SELECT DB_NAME()"

# Check tables
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d QuanLyQuanAn -Q "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE'"

# Check triggers
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d QuanLyQuanAn -Q "SELECT COUNT(*) FROM sys.triggers WHERE type='TR'"

# Check users
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d QuanLyQuanAn -Q "SELECT COUNT(*) FROM Users"
```

---

## 📁 File Structure

```
QuanLyQuanAn/
├── Database/
│   └── QuanLyQuanAn.sql← SQL script (MAIN)
├── SETUP.md          ← Overview (READ THIS)
├── SETUP_AUTOMATIC.md   ← Automated setup
├── SETUP_MANUAL.md← Manual methods
├── SETUP_TROUBLESHOOTING.md      ← Error solutions
├── SETUP_REFERENCE.md            ← Quick commands (THIS FILE)
├── GUIDE.md        ← Project documentation
├── QuanLyQuanAn.sln
└── Projects...
```

---

## 🔐 Security Notes

- **Default Password:** `123456`
  ```
  ⚠️ CHANGE THIS IMMEDIATELY!
  ```

- **Change SQL Password:**
  ```sql
  ALTER LOGIN QuanAnUser WITH PASSWORD = 'NewSecurePassword'
  ```

- **Enable Windows Auth:**
  ```
  Recommended for development
  More secure than SQL Auth
  ```

---

## 🐛 Common Issues Quick Fix

| Issue | Fix |
|-------|-----|
| LocalDB not found | Install Visual Studio with LocalDB |
| Database exists | Script auto deletes old DB |
| Access denied | Run Command Prompt as Administrator |
| File not found | Copy Database\QuanLyQuanAn.sql |
| Timeout | Start LocalDB: `sqllocaldb start MSSQLLocalDB` |
| Table not found | Run full SQL script from Database folder |

---

## 📊 Sample SQL Queries

### View all tables
```sql
USE QuanLyQuanAn
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE'
ORDER BY TABLE_NAME
```

### Count records in each table
```sql
USE QuanLyQuanAn
SELECT
  (SELECT COUNT(*) FROM Ban) as Ban,
  (SELECT COUNT(*) FROM MonAn) as MonAn,
  (SELECT COUNT(*) FROM DanhMuc) as DanhMuc,
  (SELECT COUNT(*) FROM KhachHang) as KhachHang,
  (SELECT COUNT(*) FROM Users) as Users
```

### View all bàn (tables)
```sql
SELECT * FROM Ban ORDER BY MaBan
```

### View all dishes
```sql
SELECT ma.TenMonAn, dm.TenDanhMuc, ma.DonGia
FROM MonAn ma
JOIN DanhMuc dm ON ma.MaDanhMuc = dm.MaDanhMuc
ORDER BY dm.TenDanhMuc, ma.TenMonAn
```

### View all customers
```sql
SELECT TenKhachHang, SoDienThoai, DiemTichLuy, LoaiThanhVien
FROM KhachHang
ORDER BY DiemTichLuy DESC
```

---

## 🔄 Database Maintenance

### Backup Database
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "BACKUP DATABASE QuanLyQuanAn TO DISK='QuanLyQuanAn.bak'"
```

### Restore Database
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "RESTORE DATABASE QuanLyQuanAn FROM DISK='QuanLyQuanAn.bak'"
```

### Check Database Integrity
```sql
DBCC CHECKDB (QuanLyQuanAn)
```

### Shrink Database
```sql
DBCC SHRINKDATABASE (QuanLyQuanAn, 10)
```

### Clear All Data
```sql
EXEC sp_MSForEachTable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'
EXEC sp_MSForEachTable 'DELETE FROM ?'
EXEC sp_MSForEachTable 'ALTER TABLE ? CHECK CONSTRAINT ALL'
```

---

## 📞 Support Files

- **Setup Overview:** SETUP.md
- **Automatic Setup:** SETUP_AUTOMATIC.md
- **Manual Setup:** SETUP_MANUAL.md
- **Troubleshooting:** SETUP_TROUBLESHOOTING.md
- **Project Info:** GUIDE.md
- **SQL Script:** Database/QuanLyQuanAn.sql

---

## ✅ Checklist

- [ ] LocalDB installed
- [ ] Database created
- [ ] Tables verified
- [ ] Connection string updated
- [ ] Project builds successfully
- [ ] Application runs
- [ ] Can login with credentials
- [ ] Database operations work

---

**Last Updated:** 2024
**Need help?** See specific SETUP_*.md files
