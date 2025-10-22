# FIX LOI: "Cannot open database 'QuanLyQuanAn'"

## Van de ban dang gap:
```
Loi nghiep vu - ??ng ky: Loi khi kiem tra tai khoan: Loi khi thuc thi scalar: 
Cannot open database "QuanLyQuanAn" requested by the login. 
The login failed. Login failed for user 'LAPTOP-9LR265B7\HP'.
```

## NGUYEN NHAN:
Database "QuanLyQuanAn" CHUA DUOC TAO

## GIAI PHAP NHANH (3 BUOC):

### BUOC 1: Chay script tao database

**CACH 1 - PowerShell (DE NHAT):**
1. Mo PowerShell AS ADMINISTRATOR
2. Di den thu muc project
3. Chay lenh:
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
.\Deploy-Database.ps1
```
4. Chon "Y" khi duoc hoi cap nhat App.config

**CACH 2 - Chay file BAT:**
1. Click phai vao file: `Setup-Database-Simple.bat`
2. Chon "Run as administrator"
3. Doi script chay xong
4. Ghi nho connection string hien ra

**CACH 3 - Su dung SSMS:**
1. Mo SQL Server Management Studio
2. Ket noi den server (uu tien LocalDB)
3. Mo file: `Database_QuanLyQuanAn.sql`
4. Nhan F5 de chay
5. Doi den khi thay "TAO DATABASE THANH CONG!"

### BUOC 2: Cap nhat App.config

1. Mo file: `QuanLyQuanAn.GUI\App.config`
2. Tim den phan `<connectionStrings>`
3. Bo comment (xoa `<!--` va `-->`) o connection string phu hop
4. Hoac copy connection string tu script vua chay

**Vi du voi LocalDB:**
```xml
<connectionStrings>
  <add name="QuanLyQuanAnDB" 
       connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### BUOC 3: Rebuild va chay lai

1. Visual Studio > Build > Rebuild Solution
2. Nhan F5 de chay
3. Thu dang ky tai khoan moi

## KIEM TRA DATABASE DA TON TAI CHUA:

```sql
-- Mo SSMS va chay lenh nay:
SELECT name FROM sys.databases WHERE name = 'QuanLyQuanAn'

-- Neu co ket qua thi database da ton tai
-- Neu khong co ket qua thi can tao database
```

## LAM GI NEU VAN BI LOI:

### Loi 1: sqllocaldb khong ton tai
**Giai phap:** Cai dat SQL Server LocalDB
- Tai: https://www.microsoft.com/sql-server/sql-server-downloads
- Chon "Download now" > "Express" > Cai dat "LocalDB"

### Loi 2: Login failed for user
**Giai phap:** 
1. Chay Visual Studio voi quyen Administrator
2. Hoac dung SQL Authentication:
```xml
connectionString="Data Source=...;User ID=sa;Password=yourpassword;Initial Catalog=QuanLyQuanAn"
```

### Loi 3: Timeout expired
**Giai phap:** Tang timeout:
```xml
connectionString="...;Connection Timeout=60"
```

## CAC SERVER CO THE SU DUNG:

| Loai | Connection String |
|------|-------------------|
| LocalDB | (localdb)\MSSQLLocalDB |
| SQL Server | . hoac localhost |
| SQL Server Express | .\SQLEXPRESS |
| Named Instance | .\TEN_INSTANCE |

## XAC DINH SQL SERVER NAO DANG CHAY:

**Cach 1 - Command Line:**
```cmd
sc query MSSQLSERVER
sc query MSSQL$SQLEXPRESS
sqllocaldb info
```

**Cach 2 - Windows Services:**
1. Win + R > `services.msc`
2. Tim "SQL Server"
3. Xem Status co phai "Running" khong

**Cach 3 - SQL Server Configuration Manager:**
1. Mo SQL Server Configuration Manager
2. Xem SQL Server Services
3. Kiem tra service nao dang chay

## TEST KET NOI:

Tao file test `TestConnection.cs`:
```csharp
using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string[] servers = {
            "(localdb)\\MSSQLLocalDB",
            ".",
            ".\\SQLEXPRESS"
        };

        foreach (var server in servers)
        {
            try
            {
                string connStr = $"Data Source={server};Integrated Security=True;Connect Timeout=5";
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    Console.WriteLine($"SUCCESS: {server}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FAILED: {server} - {ex.Message}");
            }
        }
        Console.ReadLine();
    }
}
```

## TOM TAT NHANH:

```
1. Chay: Deploy-Database.ps1 (PowerShell)
2. Chon Y de tu dong cap nhat App.config
3. Rebuild solution
4. Chay ung dung
5. Dang ky / Dang nhap
```

## NEU VAN KHONG DUOC:

Gui thong tin sau:
1. Screenshot loi day du
2. Ket qua cua: `SELECT @@VERSION` trong SSMS
3. Noi dung file App.config
4. Ket qua cua: `sqllocaldb info`

---

**Lien he ho tro:**
- GitHub Issues: https://github.com/MingC2704/QuanLyQuanAn/issues
- Tao Issue moi voi label "bug"
