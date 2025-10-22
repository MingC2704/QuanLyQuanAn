# KHAC PHUC LOI "CANNOT OPEN DATABASE"

## Loi: Cannot open database 'QuanLyQuanAn' requested by the login

### Nguyen nhan:
1. Database chua duoc tao
2. SQL Server chua chay
3. Connection string khong dung

## CACH 1: Chay file BAT (De nhat)

### Buoc 1: Chay file Create-Database.bat
```
1. Click doi vao file Create-Database.bat
2. Chon "Run as administrator" (Chay voi quyen quan tri)
3. Doi script chay xong
```

### Buoc 2: Kiem tra ket qua
- Neu thanh cong: Se hien "TAO DATABASE THANH CONG!"
- Neu loi: Xem phan "CACH 2" ben duoi

## CACH 2: Tao bang tay voi SSMS

### Buoc 1: Mo SQL Server Management Studio (SSMS)

### Buoc 2: Ket noi den SQL Server
- **Server name**: Chon mot trong cac option:
  - `(localdb)\MSSQLLocalDB` (LocalDB - khuyen nghi)
  - `.` hoac `localhost` (SQL Server)
  - `.\SQLEXPRESS` (SQL Server Express)
- **Authentication**: Windows Authentication
- Click **Connect**

### Buoc 3: Chay script SQL
1. Mo file `Database_QuanLyQuanAn.sql`
2. Click nut **Execute** (hoac nhan F5)
3. Doi script chay xong

### Buoc 4: Kiem tra database
```sql
USE QuanLyQuanAn;
SELECT * FROM Users;
```

## CACH 3: Su dung Command Line

### Voi LocalDB:
```cmd
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database_QuanLyQuanAn.sql"
```

### Voi SQL Server:
```cmd
sqlcmd -S "." -E -i "Database_QuanLyQuanAn.sql"
```

### Voi SQL Server Express:
```cmd
sqlcmd -S ".\SQLEXPRESS" -E -i "Database_QuanLyQuanAn.sql"
```

## CAP NHAT CONNECTION STRING

Sau khi tao database thanh cong, cap nhat file `App.config`:

### Buoc 1: Mo file
```
QuanLyQuanAn.GUI\App.config
```

### Buoc 2: Tim phan connectionStrings

### Buoc 3: Chon connection string phu hop

#### Option 1: LocalDB (Khuyen nghi)
```xml
<add name="QuanLyQuanAnDB" 
     connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
     providerName="System.Data.SqlClient" />
```

#### Option 2: SQL Server
```xml
<add name="QuanLyQuanAnDB" 
     connectionString="Data Source=.;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
     providerName="System.Data.SqlClient" />
```

#### Option 3: SQL Server Express
```xml
<add name="QuanLyQuanAnDB" 
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
     providerName="System.Data.SqlClient" />
```

## KIEM TRA SQL SERVER DANG CHAY

### Windows Services:
1. Nhan `Win + R`, go `services.msc`, Enter
2. Tim "SQL Server" hoac "SQL Server (SQLEXPRESS)"
3. Kiem tra Status = "Running"
4. Neu chua chay, click phai chon "Start"

### Command Line:
```cmd
REM Kiem tra SQL Server
sc query MSSQLSERVER

REM Kiem tra SQL Server Express
sc query MSSQL$SQLEXPRESS

REM Kiem tra LocalDB
sqllocaldb info
sqllocaldb start MSSQLLocalDB
```

## CAI DAT SQL SERVER (Neu chua co)

### LocalDB (Nhe nhat - Khuyen nghi)
1. Tai SQL Server Express: https://www.microsoft.com/sql-server/sql-server-downloads
2. Chon "Download now" ben duoi "Express"
3. Chon cai dat "Basic"
4. Trong qua trinh cai, chon "LocalDB"

### SQL Server Express (Day du hon)
1. Tai SQL Server Express
2. Cai dat voi option "Custom"
3. Chon "Database Engine Services"
4. Chon "SQL Server Management Tools"

## XU LY CAC LOI KHAC

### Loi: Login failed for user
**Nguyen nhan**: Khong co quyen truy cap

**Giai phap**:
1. Chay SSMS voi quyen Administrator
2. Hoac them user hien tai vao SQL Server

### Loi: Cannot connect to SQL Server
**Nguyen nhan**: SQL Server chua chay

**Giai phap**:
1. Khoi dong SQL Server Service
2. Hoac khoi dong lai may tinh

### Loi: Timeout expired
**Nguyen nhan**: Script chay qua lau

**Giai phap**:
1. Tang timeout trong connection string:
```xml
connectionString="...;Connection Timeout=60"
```

## LIEN HE HO TRO

Neu van con loi, cung cap thong tin sau:
1. Phien ban SQL Server: `SELECT @@VERSION`
2. Loi cu the trong Output window
3. Screenshot cua loi

---

**Luu y**: File nay duoc viet khong dau de tranh loi hien thi trong mot so console/terminal.
