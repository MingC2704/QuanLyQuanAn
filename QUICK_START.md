# 🚀 QUICK START GUIDE

## ✅ Status
**All issues fixed. Application ready to use.**

---

## 🎯 Quick Actions

### 1️⃣ Start Application
```bash
# Option A: Press F5 in Visual Studio
# Option B: Run executable
QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe
```

### 2️⃣ Login
```
Username: admin
Password: 123456
```

### 3️⃣ Main Menu
- **Bán Hàng** - POS System (Point of Sale)
- **Quản Lý Bàn** - Table Management
- **Quản Lý Món Ăn** - Dish Management
- **Quản Lý Danh Mục** - Category Management
- **Báo Cáo & Thống Kê** - Reports & Statistics

---

## 🔧 If Problems Occur

### Issue: App won't start
```bash
# Ensure LocalDB is running
sqllocaldb start MSSQLLocalDB
```

### Issue: Reports error
```bash
# Copy report files
cd QuanLyQuanAn.GUI
CopyReports.bat
```

### Issue: Database error
```bash
# Re-create database
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"
```

---

## 📂 Important Files

| File | Purpose |
|------|---------|
| `App.config` | Database connection string |
| `DatabaseHelper.cs` | Database connection logic |
| `Database\QuanLyQuanAn.sql` | Database setup script |
| `Reports\*.rdlc` | RDLC report files |
| `CopyReports.bat` | Auto-copy reports script |

---

## ✨ What's Fixed

✅ Database connection (LocalDB)
✅ All tables created  
✅ Sample data loaded
✅ RDLC reports available
✅ Application builds successfully

---

## 🎯 Next Steps

1. Run the application (F5)
2. Log in with admin/123456
3. Explore features
4. Create test transactions
5. View reports

---

**Ready? Press F5! 🚀**
