# CAI DAT NHANH CHO SERVER CUA BAN

## Server cua ban: LAPTOP-9LR265B7\SQLEXPRESS01

---

## 3 BUOC DON GIAN

### BUOC 1: Kiem tra SQL Server
```cmd
sc query MSSQL$SQLEXPRESS01
```
Phai thay: `STATE: 4 RUNNING`

### BUOC 2: Tao Database
```cmd
Create-Database-MyServer.bat
```
Hoac:
```powershell
.\Create-Database-MyServer.ps1
```

### BUOC 3: Chay ung dung
- Visual Studio > F5
- Dang nhap: `admin` / `admin`

---

## XONG! ?

File App.config da duoc cap nhat tu dong!

---

## Gap loi?

### Loi: Login failed
**Giai phap:** Chay Visual Studio AS ADMINISTRATOR

### Loi: Cannot open database
**Giai phap:** Chay lai `Create-Database-MyServer.bat`

### Loi: Network error
**Giai phap:** 
```cmd
net start MSSQL$SQLEXPRESS01
net start SQLBrowser
```

---

## Chi tiet

Xem: [HUONG_DAN_CHO_SERVER_CUA_BAN.md](HUONG_DAN_CHO_SERVER_CUA_BAN.md)

---

**Connection String:**
```
Data Source=LAPTOP-9LR265B7\SQLEXPRESS01;Initial Catalog=QuanLyQuanAn;Integrated Security=True
```
