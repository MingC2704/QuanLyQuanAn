# 🛠️ USEFUL COMMANDS & SCRIPTS

## 🗄️ LocalDB Commands

### Start LocalDB
```bash
sqllocaldb start MSSQLLocalDB
```

### Stop LocalDB
```bash
sqllocaldb stop MSSQLLocalDB
```

### List LocalDB Instances
```bash
sqllocaldb info
```

### Delete LocalDB (Fresh Start)
```bash
sqllocaldb delete MSSQLLocalDB
```

### Create Fresh LocalDB
```bash
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

---

## 📊 Database Commands

### Create/Reset Database
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"
```

### Check Database Exists
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "SELECT COUNT(*) FROM sys.databases WHERE name='QuanLyQuanAn'"
```

### List All Tables
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d QuanLyQuanAn -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME"
```

### Count Records in Table
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d QuanLyQuanAn -Q "SELECT 'Users' AS TableName, COUNT(*) AS RecordCount FROM Users UNION SELECT 'Ban', COUNT(*) FROM Ban UNION SELECT 'MonAn', COUNT(*) FROM MonAn"
```

### View All Data in Ban Table
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d QuanLyQuanAn -Q "SELECT * FROM Ban"
```

### Delete Database
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "DROP DATABASE QuanLyQuanAn"
```

---

## 🔄 Project Build Commands

### Build Solution
```bash
msbuild QuanLyQuanAn.sln /t:Build
```

### Clean Solution
```bash
msbuild QuanLyQuanAn.sln /t:Clean
```

### Rebuild Solution
```bash
msbuild QuanLyQuanAn.sln /t:Clean,Build
```

### Build Specific Project
```bash
msbuild QuanLyQuanAn.GUI/QuanLyQuanAn.GUI.csproj /t:Build
```

---

## 📄 Report Commands

### Copy Report Files (Manual)
```bash
cd QuanLyQuanAn.GUI
CopyReports.bat
```

### Copy Files with PowerShell
```powershell
Copy-Item -Path "QuanLyQuanAn.GUI\Reports\*.rdlc" `
 -Destination "QuanLyQuanAn.GUI\bin\Debug\Reports\" -Force
```

### Verify Report Files
```powershell
Get-ChildItem "QuanLyQuanAn.GUI\bin\Debug\Reports\*.rdlc" | 
  Select-Object Name, @{N="Size(KB)";E={[math]::Round($_.Length/1KB,2)}}
```

---

## 🎯 Application Commands

### Run Application
```bash
# From solution directory:
QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe
```

### Run with Debug Info
```bash
# From Visual Studio:
F5 (Start Debugging)
Ctrl+F5 (Start Without Debugging)
```

---

## 📋 File Management

### List All RDLC Files
```bash
dir /s *.rdlc
```

### Find Large Files
```bash
Get-ChildItem -Recurse | Where-Object {$_.Length -gt 1MB} | Select-Object FullName, @{N="Size(MB)";E={[math]::Round($_.Length/1MB,2)}}
```

### Clean Build Artifacts
```bash
Get-ChildItem -Path "QuanLyQuanAn.*" -Include "bin","obj" -Recurse -Force | 
  Remove-Item -Recurse -Force
```

---

## 🐛 Troubleshooting Commands

### Test Database Connection
```csharp
// Add this to Program.cs temporarily:
using QuanLyQuanAn.DAL;

if (DatabaseHelper.Instance.TestConnection())
{
    MessageBox.Show("Database connected successfully!");
}
else
{
    MessageBox.Show("Database connection failed!");
}
```

### Check Connection String
```powershell
# Read from config
Get-Content "QuanLyQuanAn.GUI\App.config" | Select-String "connectionString"
```

### Verify Visual Studio Build
```bash
# Check output
Get-ChildItem "QuanLyQuanAn.GUI\bin\Debug\" -Recurse
```

### Check for Missing Files
```powershell
# Verify DLL files exist
Get-ChildItem "QuanLyQuanAn.GUI\bin\Debug\" -Filter "*.dll" | Select-Object Name
```

---

## 🔗 Git Commands

### Check Repository Status
```bash
git status
```

### View Recent Commits
```bash
git log --oneline -10
```

### Check Current Branch
```bash
git branch
```

### Update Repository
```bash
git pull origin update-cua-Cuong
```

---

## 🔒 Backup Commands

### Backup Database
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "BACKUP DATABASE QuanLyQuanAn TO DISK='QuanLyQuanAn_backup.bak'"
```

### Backup Project Files
```bash
# Create zip of project
# (Use Windows right-click "Send to > Compressed (zipped) folder")
# Or use PowerShell:
Compress-Archive -Path "QuanLyQuanAn\" -DestinationPath "QuanLyQuanAn_backup.zip" -Force
```

---

## 📊 Useful Queries

### Get All Users
```sql
SELECT UserID, Username, FullName, Role, CreateDate FROM Users;
```

### Get All Tables and Record Counts
```sql
EXEC sp_MSForEachTable 'SELECT ''?'' AS TableName, COUNT(*) AS RecordCount FROM ?';
```

### Get Database Size
```sql
EXEC sp_spaceused;
```

### Get All Indexes
```sql
SELECT * FROM sys.indexes WHERE database_id = DB_ID('QuanLyQuanAn');
```

### Get All Triggers
```sql
SELECT * FROM sys.triggers WHERE database_id = DB_ID('QuanLyQuanAn');
```

---

## 💾 Emergency Reset

### Full Reset (DESTRUCTIVE - Use with caution!)
```bash
# Step 1: Stop LocalDB
sqllocaldb stop MSSQLLocalDB

# Step 2: Delete LocalDB (all data lost)
sqllocaldb delete MSSQLLocalDB

# Step 3: Create fresh instance
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB

# Step 4: Setup database
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"

# Step 5: Copy reports
cd QuanLyQuanAn.GUI
CopyReports.bat

# Step 6: Clean build
msbuild QuanLyQuanAn.sln /t:Clean,Build
```

---

## 📞 Quick Reference

| Task | Command |
|------|---------|
| Start app | `F5` or `QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe` |
| Setup database | `sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"` |
| Copy reports | `cd QuanLyQuanAn.GUI && CopyReports.bat` |
| Build project | `msbuild QuanLyQuanAn.sln /t:Build` |
| Check status | `sqllocaldb info` |
| Clean up | `msbuild QuanLyQuanAn.sln /t:Clean` |

---

**Last Updated:** October 25, 2025
**Version:** 1.0
**Status:** ✅ Ready to Use
