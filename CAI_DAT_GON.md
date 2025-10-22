# HUONG DAN CAI DAT - GON NHAN

## 3 BUOC DON GIAN

### BUOC 1: Tao Database

**Option A - PowerShell (TU DONG):**
```
Click phai: Deploy-Database.ps1 > Run with PowerShell
```

**Option B - BAT file:**
```
Click doi: Setup-Database-Simple.bat
```

**Option C - SSMS:**
```
1. Mo SQL Server Management Studio
2. Mo file: Database_QuanLyQuanAn.sql
3. Nhan F5
```

### BUOC 2: Cap nhat App.config

Mo file: `QuanLyQuanAn.GUI\App.config`

Sua connection string theo SQL Server cua ban:

```xml
<!-- LocalDB -->
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyQuanAn;Integrated Security=True

<!-- SQL Server -->
Data Source=.;Initial Catalog=QuanLyQuanAn;Integrated Security=True

<!-- SQL Server Express -->
Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanAn;Integrated Security=True
```

### BUOC 3: Chay ung dung

1. Visual Studio > Nhan F5
2. Dang nhap: **admin** / **admin**

## GAP LOI?

### Loi database khong ton tai:
- Chay lai BUOC 1

### Loi ket noi:
- Kiem tra SQL Server dang chay
- Kiem tra connection string dung

### Chi tiet:
Xem file: `KHAC_PHUC_LOI_DATABASE.md`

## TAI KHOAN MAC DINH

```
Admin:     admin / admin
Quan Ly:   quanly / quanly123
Nhan Vien: nhanvien1 / nhanvien123
```

## CHUC NANG

- [x] Dang nhap / Dang ky
- [x] Ban hang
- [x] Quan ly mon an
- [x] Quan ly ban
- [ ] Thong ke (dang phat trien)

## HO TRO

- GitHub: https://github.com/MingC2704/QuanLyQuanAn
- Issues: https://github.com/MingC2704/QuanLyQuanAn/issues

---
**Luu y**: Cac file .md duoc viet khong dau de de doc tren console
