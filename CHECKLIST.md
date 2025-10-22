# CHECKLIST - CAI DAT BUOC DI BUOC

## [ ] 1. CHUAN BI

- [ ] Da cai dat Visual Studio 2017+
- [ ] Da cai dat .NET Framework 4.7.2
- [ ] Da cai dat SQL Server / LocalDB / SQL Server Express
- [ ] Da clone project tu GitHub

## [ ] 2. TAO DATABASE

Chon 1 trong 3 cach:

### Cach A: PowerShell (Khuyen nghi)
- [ ] Mo PowerShell AS ADMINISTRATOR
- [ ] Chay: `Set-ExecutionPolicy RemoteSigned -Scope CurrentUser`
- [ ] Chay: `.\Deploy-Database.ps1`
- [ ] Chon "Y" khi duoc hoi cap nhat App.config
- [ ] Thay thong bao "TAO DATABASE THANH CONG!"

### Cach B: BAT file
- [ ] Click phai: `Setup-Database-Simple.bat`
- [ ] Chon "Run as administrator"
- [ ] Ghi nho connection string hien ra

### Cach C: SSMS
- [ ] Mo SQL Server Management Studio
- [ ] Ket noi den server
- [ ] Mo file: `Database_QuanLyQuanAn.sql`
- [ ] Nhan F5
- [ ] Kiem tra khong co loi

## [ ] 3. KIEM TRA DATABASE

- [ ] Mo SSMS
- [ ] Chay: `SELECT * FROM QuanLyQuanAn.dbo.Users`
- [ ] Thay 3 user: admin, quanly, nhanvien1

## [ ] 4. CAP NHAT APP.CONFIG

- [ ] Mo file: `QuanLyQuanAn.GUI\App.config`
- [ ] Tim `<connectionStrings>`
- [ ] Chon connection string phu hop:
  - [ ] LocalDB: `(localdb)\MSSQLLocalDB`
  - [ ] SQL Server: `.`
  - [ ] SQL Express: `.\SQLEXPRESS`
- [ ] Luu file

## [ ] 5. BUILD PROJECT

- [ ] Mo Visual Studio
- [ ] Mo solution: `QuanLyQuanAn.sln`
- [ ] Build > Rebuild Solution (Ctrl + Shift + B)
- [ ] Kiem tra khong co loi
- [ ] Thay thong bao "Build succeeded"

## [ ] 6. CHAY UNG DUNG

- [ ] Nhan F5 hoac click Start
- [ ] Thay form Login hien ra
- [ ] Khong co loi khi khoi dong

## [ ] 7. TEST DANG NHAP

- [ ] Thu dang nhap voi: admin / admin
- [ ] Thay form Main hien ra
- [ ] Thay menu: Ban Hang, Chuc Nang, He Thong

## [ ] 8. TEST DANG KY

- [ ] Quay lai form Login
- [ ] Click "Dang ki tai day!"
- [ ] Dien thong tin:
  - [ ] Tai khoan: test123
  - [ ] Mat khau: 123456
  - [ ] Xac nhan: 123456
  - [ ] Ho ten: Test User
- [ ] Click "Dang Ky"
- [ ] Thay thong bao thanh cong

## [ ] 9. TEST CHUC NANG

- [ ] Dang nhap voi tai khoan vua tao
- [ ] Thu mo cac chuc nang:
  - [ ] Ban Hang
  - [ ] Quan Ly Mon An
  - [ ] Quan Ly Ban
- [ ] Kiem tra khong co loi

## [ ] 10. HOAN THANH

- [ ] Tat ca chuc nang hoat dong tot
- [ ] Khong co loi khi su dung
- [ ] Co the dang nhap / dang xuat
- [ ] Co the dang ky tai khoan moi

---

## NEU GAP LOI O BUOC NAO:

### Buoc 2 (Tao Database):
? Xem: `FIX_LOI_DATABASE.md`

### Buoc 5 (Build):
? Clean Solution > Rebuild
? Kiem tra References

### Buoc 6 (Chay):
? Kiem tra App.config
? Kiem tra SQL Server dang chay

### Buoc 7 (Dang nhap):
? Kiem tra database co 3 user
? Chay lai script tao database

### Buoc 8 (Dang ky):
? Kiem tra ket noi database
? Kiem tra bang Users ton tai

---

## FILE CAN KIEM TRA:

```
QuanLyQuanAn/
??? Database_QuanLyQuanAn.sql     ? Script tao DB
??? Deploy-Database.ps1           ? Script PowerShell
??? Setup-Database-Simple.bat     ? Script BAT
??? QuanLyQuanAn.GUI/
?   ??? App.config                ? Connection string
??? QuanLyQuanAn.sln              ? Solution file
```

## LENH HUU ICH:

### Kiem tra SQL Server:
```cmd
sc query MSSQLSERVER
sqllocaldb info
```

### Test ket noi:
```sql
SELECT @@VERSION
SELECT name FROM sys.databases WHERE name = 'QuanLyQuanAn'
SELECT * FROM QuanLyQuanAn.dbo.Users
```

### Rebuild project:
```
Visual Studio > Build > Clean Solution
Visual Studio > Build > Rebuild Solution
```

---

**Thoi gian uoc tinh:** 10-15 phut

**Yeu cau:** SQL Server + Visual Studio + .NET Framework 4.7.2
