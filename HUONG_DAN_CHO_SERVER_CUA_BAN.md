# HUONG DAN CAI DAT CHO SERVER: LAPTOP-9LR265B7\SQLEXPRESS01

## THONG TIN SQL SERVER CUA BAN

```
Server Name: LAPTOP-9LR265B7\SQLEXPRESS01
Instance: SQLEXPRESS01
Type: SQL Server Express
```

---

## CAC BUOC CAI DAT

### BUOC 1: Kiem tra SQL Server dang chay

**Cach 1 - Command Line:**
```cmd
sc query MSSQL$SQLEXPRESS01
```

Ket qua phai la: `STATE: 4 RUNNING`

**Neu chua chay, khoi dong:**
```cmd
net start MSSQL$SQLEXPRESS01
```

**Cach 2 - Windows Services:**
1. Win + R > `services.msc`
2. Tim "SQL Server (SQLEXPRESS01)"
3. Kiem tra Status = "Running"
4. Neu chua chay, click phai > Start

---

### BUOC 2: Tao Database

**CACH 1 - Chay BAT file (DE NHAT):**
```cmd
Create-Database-MyServer.bat
```

**CACH 2 - Chay PowerShell:**
```powershell
.\Create-Database-MyServer.ps1
```

**CACH 3 - Su dung SSMS:**
1. Mo SQL Server Management Studio
2. Ket noi:
   - Server name: `LAPTOP-9LR265B7\SQLEXPRESS01`
   - Authentication: Windows Authentication
3. Mo file: `Database_QuanLyQuanAn.sql`
4. Nhan F5 de chay

**CACH 4 - Command Line:**
```cmd
sqlcmd -S "LAPTOP-9LR265B7\SQLEXPRESS01" -E -i "Database_QuanLyQuanAn.sql"
```

---

### BUOC 3: Kiem tra Database da duoc tao

**SSMS:**
1. Mo SSMS
2. Ket noi den server
3. Xem Databases > Nen thay "QuanLyQuanAn"

**Command Line:**
```cmd
sqlcmd -S "LAPTOP-9LR265B7\SQLEXPRESS01" -E -Q "SELECT name FROM sys.databases WHERE name='QuanLyQuanAn'"
```

**Kiem tra bang Users:**
```cmd
sqlcmd -S "LAPTOP-9LR265B7\SQLEXPRESS01" -E -d "QuanLyQuanAn" -Q "SELECT * FROM Users"
```

---

### BUOC 4: Kiem tra App.config

File `QuanLyQuanAn.GUI\App.config` da duoc cap nhat sang:

```xml
<add name="QuanLyQuanAnDB" 
     connectionString="Data Source=LAPTOP-9LR265B7\SQLEXPRESS01;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
     providerName="System.Data.SqlClient" />
```

**Kiem tra thu cong:**
1. Mo file: `QuanLyQuanAn.GUI\App.config`
2. Tim `<connectionStrings>`
3. Dam bao Data Source = `LAPTOP-9LR265B7\SQLEXPRESS01`

---

### BUOC 5: Rebuild va chay ung dung

1. **Rebuild Solution:**
   - Visual Studio > Build > Rebuild Solution
   - Hoac nhan Ctrl + Shift + B

2. **Chay ung dung:**
   - Nhan F5
   - Hoac Debug > Start Debugging

3. **Dang nhap:**
   - Tai khoan: `admin`
   - Mat khau: `admin`

---

## XU LY LOI

### Loi 1: "Login failed for user 'LAPTOP-9LR265B7\HP'"

**Nguyen nhan:** User chua co quyen truy cap database

**Giai phap:**

**Option A - Them user vao SQL Server:**
1. Mo SSMS
2. Ket noi den `LAPTOP-9LR265B7\SQLEXPRESS01`
3. Security > Logins
4. Click phai > New Login
5. Login name: `LAPTOP-9LR265B7\HP`
6. Server roles: tick "sysadmin"
7. Click OK

**Option B - Chay Visual Studio AS ADMINISTRATOR:**
1. Click phai vao Visual Studio
2. Chon "Run as administrator"
3. Mo solution va chay lai

---

### Loi 2: "Cannot open database 'QuanLyQuanAn'"

**Nguyen nhan:** Database chua duoc tao

**Giai phap:**
```cmd
Create-Database-MyServer.bat
```

---

### Loi 3: "A network-related error occurred"

**Nguyen nhan:** SQL Server chua chay hoac khong ket noi duoc

**Giai phap:**

1. **Kiem tra service:**
   ```cmd
   sc query MSSQL$SQLEXPRESS01
   ```

2. **Khoi dong service:**
   ```cmd
   net start MSSQL$SQLEXPRESS01
   ```

3. **Bat SQL Server Browser:**
   ```cmd
   net start SQLBrowser
   ```

4. **Kiem tra SQL Server Configuration Manager:**
   - Mo SQL Server Configuration Manager
   - SQL Server Network Configuration
   - Protocols for SQLEXPRESS01
   - Dam bao "TCP/IP" va "Named Pipes" duoc Enable

---

### Loi 4: "sqlcmd is not recognized"

**Nguyen nhan:** SQL Server Command Line Tools chua duoc cai dat

**Giai phap:**
- Da duoc cai dat cung SQL Server Express
- Neu chua co, cai dat tu: https://aka.ms/odbc171

---

## TEST KET NOI

**Test co ban:**
```cmd
sqlcmd -S "LAPTOP-9LR265B7\SQLEXPRESS01" -E -Q "SELECT @@VERSION"
```

**Test database:**
```cmd
sqlcmd -S "LAPTOP-9LR265B7\SQLEXPRESS01" -E -d "QuanLyQuanAn" -Q "SELECT COUNT(*) FROM Users"
```

Ket qua phai la: 3 (co 3 users mac dinh)

---

## TAI KHOAN MAC DINH

| Vai tro | Tai khoan | Mat khau | Mo ta |
|---------|-----------|----------|-------|
| Admin | admin | admin | Quan tri vien |
| Quan Ly | quanly | quanly123 | Quan ly |
| Nhan Vien | nhanvien1 | nhanvien123 | Nhan vien |

---

## CONNECTION STRING DAY DU

```
Data Source=LAPTOP-9LR265B7\SQLEXPRESS01;Initial Catalog=QuanLyQuanAn;Integrated Security=True
```

**Hoac voi options:**
```
Data Source=LAPTOP-9LR265B7\SQLEXPRESS01;Initial Catalog=QuanLyQuanAn;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False
```

---

## CONG CU HUU ICH

### Xem danh sach database:
```sql
SELECT name, create_date 
FROM sys.databases 
ORDER BY create_date DESC;
```

### Xem danh sach bang:
```sql
USE QuanLyQuanAn;
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE';
```

### Xem so luong records:
```sql
SELECT 
    'Users' AS TableName, COUNT(*) AS RecordCount FROM Users
UNION ALL SELECT 'DanhMuc', COUNT(*) FROM DanhMuc
UNION ALL SELECT 'MonAn', COUNT(*) FROM MonAn
UNION ALL SELECT 'Ban', COUNT(*) FROM Ban
UNION ALL SELECT 'HoaDon', COUNT(*) FROM HoaDon
UNION ALL SELECT 'ChiTietHoaDon', COUNT(*) FROM ChiTietHoaDon
UNION ALL SELECT 'KhachHang', COUNT(*) FROM KhachHang;
```

---

## BACKUP VA RESTORE

### Backup database:
```sql
BACKUP DATABASE QuanLyQuanAn 
TO DISK = 'C:\Backup\QuanLyQuanAn.bak'
WITH FORMAT, NAME = 'Full Backup of QuanLyQuanAn';
```

### Restore database:
```sql
USE master;
ALTER DATABASE QuanLyQuanAn SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE QuanLyQuanAn 
FROM DISK = 'C:\Backup\QuanLyQuanAn.bak'
WITH REPLACE;
ALTER DATABASE QuanLyQuanAn SET MULTI_USER;
```

---

## CHECKLIST

- [ ] SQL Server (SQLEXPRESS01) dang chay
- [ ] Da chay script tao database thanh cong
- [ ] Database "QuanLyQuanAn" co trong SSMS
- [ ] Co 7 bang trong database
- [ ] Co 3 users trong bang Users
- [ ] App.config co connection string dung
- [ ] Da rebuild solution
- [ ] Ung dung chay duoc
- [ ] Dang nhap thanh cong voi admin/admin
- [ ] Co the dang ky tai khoan moi

---

**Luu y:** Neu van gap loi, chay `Diagnose-SqlServer.bat` de xem chi tiet.

**Ho tro:** Neu can them ho tro, tao issue tren GitHub: https://github.com/MingC2704/QuanLyQuanAn/issues
