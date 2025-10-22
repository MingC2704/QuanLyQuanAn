# ??? QUAN LY QUAN AN - RESTAURANT MANAGEMENT SYSTEM

[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-blue)](https://dotnet.microsoft.com/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-red)](https://www.microsoft.com/sql-server)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

> ?ng d?ng qu?n lý quán ?n ???c xây d?ng b?ng C# WinForms và SQL Server

![App Screenshot](docs/screenshot.png)

---

## ?? M?C L?C

- [Gi?i thi?u](#-gi?i-thi?u)
- [Tính n?ng](#-tính-n?ng)
- [Cài ??t](#-cài-??t)
- [S? d?ng](#-s?-d?ng)
- [Ki?n trúc](#-ki?n-trúc)
- [Database](#-database)
- [Tài li?u](#-tài-li?u)
- [?óng góp](#-?óng-góp)
- [License](#-license)

---

## ?? GI?I THI?U

**Qu?n Lý Quán ?n** là ?ng d?ng qu?n lý nhà hàng/quán ?n ???c phát tri?n v?i .NET Framework 4.7.2, s? d?ng ki?n trúc 3 l?p (DAL - BUS - GUI).

### Công ngh? s? d?ng:

- **Language:** C# .NET Framework 4.7.2
- **Database:** SQL Server Express
- **UI:** WinForms
- **Architecture:** 3-Layer (DAL - BUS - GUI)

---

## ? TÍNH N?NG

### ?? Qu?n lý ng??i dùng
- ? ??ng nh?p / ??ng ký
- ? Phân quy?n: Admin, Qu?n lý, Nhân viên
- ? ??i m?t kh?u

### ?? Qu?n lý bàn
- ? Thêm/S?a/Xóa bàn
- ? Hi?n th? tr?ng thái bàn (Tr?ng/Có khách/?ã ??t)
- ? ??i màu theo tr?ng thái
- ? Qu?n lý s? ch? ng?i, v? trí

### ?? Qu?n lý món ?n
- ? Thêm/S?a/Xóa món ?n
- ? Upload hình ?nh món
- ? Qu?n lý danh m?c
- ? Qu?n lý giá, tr?ng thái

### ?? Bán hàng & Thanh toán
- ? Ch?n bàn
- ? Order món theo danh m?c
- ? Qu?n lý s? l??ng món
- ? Áp d?ng gi?m giá
- ? Thanh toán (Ti?n m?t/Chuy?n kho?n/Th?)
- ? T? ??ng c?p nh?t tr?ng thái bàn
- ? In hóa ??n (Coming soon)

### ?? Báo cáo (Coming soon)
- ? Doanh thu theo ngày/tháng
- ? Món bán ch?y
- ? Th?ng kê khách hàng

---

## ?? CÀI ??T

### Yêu c?u h? th?ng:

- Windows 7/8/10/11
- .NET Framework 4.7.2 tr? lên
- SQL Server Express 2019 tr? lên
- Visual Studio 2019+ (?? phát tri?n)
- 2GB RAM, 500MB ? c?ng

### Cài ??t nhanh (3 b??c):

#### 1. Clone repository

```bash
git clone https://github.com/MingC2704/QuanLyQuanAn.git
cd QuanLyQuanAn
```

#### 2. T?o database

```cmd
Recreate-Database-Fresh.bat
```

Ho?c ch?y script SQL trong SSMS:
```sql
Database_QuanLyQuanAn.sql
```

#### 3. M? và ch?y

```
1. M? file: QuanLyQuanAn.sln
2. Rebuild Solution (Ctrl + Shift + B)
3. Run (F5)
4. Login: admin / admin
```

### Chi ti?t cài ??t:

Xem file: [`START_HERE.md`](START_HERE.md)

---

## ?? S? D?NG

### ??ng nh?p

**Tài kho?n m?c ??nh:**

| Username | Password | Vai trò |
|----------|----------|---------|
| admin | admin | Admin |
| quanly | quanly123 | Qu?n lý |
| nhanvien1 | nhanvien123 | Nhân viên |

### Quy trình bán hàng:

```
1. Menu > Bán Hàng
2. Tab "Bàn" > Click ch?n bàn (màu tr?ng = Tr?ng)
3. Tab "Món ?n" > Ch?n danh m?c
4. Click món ?n > Nh?p s? l??ng > OK
5. Món hi?n th? trong "CHI TI?T HÓA ??N"
6. Nh?p gi?m giá (n?u có)
7. Click "Thanh toán"
8. Ch?n ph??ng th?c > Xác nh?n
9. Bàn t? ??ng chuy?n v? "Tr?ng"
```

### Video h??ng d?n:

Coming soon...

---

## ??? KI?N TRÚC

### 3-Layer Architecture:

```
QuanLyQuanAn/
??? QuanLyQuanAn.DAL/        # Data Access Layer
?   ??? Models/              # Các l?p entity
?   ?   ??? User.cs
?   ?   ??? Ban.cs
?   ?   ??? MonAn.cs
?   ?   ??? DanhMuc.cs
?   ?   ??? HoaDon.cs
?   ?   ??? ...
?   ??? DAO/                 # Data Access Objects
?   ?   ??? UserDAO.cs
?   ?   ??? BanDAO.cs
?   ?   ??? ...
?   ??? DatabaseHelper.cs    # K?t n?i database
?
??? QuanLyQuanAn.BUS/        # Business Logic Layer
?   ??? UserBUS.cs
?   ??? BanBUS.cs
?   ??? MonAnBUS.cs
?   ??? HoaDonBUS.cs
?   ??? ...
?
??? QuanLyQuanAn.GUI/        # Presentation Layer
    ??? FormLogin.cs
    ??? FormMain.cs
    ??? FormBanHang.cs
    ??? FormQLBAN.cs
    ??? FormQLMonAn.cs
    ??? ...
```

### Lu?ng d? li?u:

```
GUI ? BUS ? DAO ? Database
     ?
  Validate
     ?
  Process
     ?
  Return
```

---

## ??? DATABASE

### Schema:

![Database Schema](docs/database-schema.png)

### Các b?ng chính:

| B?ng | Mô t? | S? c?t |
|------|-------|--------|
| Users | Ng??i dùng | 9 |
| Ban | Bàn ?n | 6 |
| MonAn | Món ?n | 7 |
| DanhMuc | Danh m?c món | 4 |
| HoaDon | Hóa ??n | 10 |
| ChiTietHoaDon | Chi ti?t hóa ??n | 8 |
| KhachHang | Khách hàng | 7 |

### Connection String:

```xml
<add name="QuanLyQuanAnDB" 
     connectionString="Data Source=YOUR_SERVER;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
     providerName="System.Data.SqlClient" />
```

S?a `YOUR_SERVER` thành server c?a b?n (vd: `.\SQLEXPRESS`)

---

## ?? TÀI LI?U

### H??ng d?n cài ??t:
- [`START_HERE.md`](START_HERE.md) - B?t ??u t?i ?ây
- [`QUICK_START.md`](QUICK_START.md) - H??ng d?n nhanh
- [`HOAN_THANH_SETUP.md`](HOAN_THANH_SETUP.md) - Hoàn thành setup

### X? lý l?i:
- [`XU_LY_LOI.md`](XU_LY_LOI.md) - X? lý l?i t?ng quát
- [`XU_LY_LOI_CHON_BAN.md`](XU_LY_LOI_CHON_BAN.md) - L?i ch?n bàn
- [`FIX_DAU_CHAM_HOI_TRIET_DE.md`](FIX_DAU_CHAM_HOI_TRIET_DE.md) - Fix encoding

### Database:
- [`Database_QuanLyQuanAn.sql`](Database_QuanLyQuanAn.sql) - Script t?o database
- [`Recreate-Database-Fresh.bat`](Recreate-Database-Fresh.bat) - Script t? ??ng

### T?ng k?t:
- [`TONG_KET_DATABASE_VA_PROJECT.md`](TONG_KET_DATABASE_VA_PROJECT.md) - T?ng k?t chi ti?t

---

## ?? ?ÓNG GÓP

M?i ?óng góp ??u ???c hoan nghênh!

### Cách ?óng góp:

1. Fork repository
2. T?o branch m?i (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. T?o Pull Request

### Issues:

G?p bug? [T?o issue m?i](https://github.com/MingC2704/QuanLyQuanAn/issues)

---

## ?? LICENSE

D? án ???c phát hành d??i gi?y phép MIT. Xem file [LICENSE](LICENSE) ?? bi?t thêm chi ti?t.

---

## ?? AUTHOR

**MingC2704**

- GitHub: [@MingC2704](https://github.com/MingC2704)
- Repository: [QuanLyQuanAn](https://github.com/MingC2704/QuanLyQuanAn)

---

## ? STAR THIS REPO

N?u th?y project h?u ích, ??ng quên cho repo m?t ?!

---

## ?? H? TR?

C?n h? tr?? 
- ?? T?o issue trên GitHub
- ?? ??c tài li?u trong folder `docs/`
- ?? Liên h? qua GitHub

---

## ?? ROADMAP

### Version 1.0 (Completed) ?
- [x] Qu?n lý ng??i dùng
- [x] Qu?n lý bàn
- [x] Qu?n lý món ?n
- [x] Bán hàng c? b?n
- [x] Thanh toán

### Version 1.5 (In Progress) ?
- [x] Upload hình ?nh món ?n
- [x] Hi?n th? bàn ?ang ch?n
- [x] Fix encoding UTF-8
- [ ] In hóa ??n
- [ ] Chuy?n bàn
- [ ] G?p ??n

### Version 2.0 (Planned) ??
- [ ] Báo cáo doanh thu
- [ ] Th?ng kê món bán ch?y
- [ ] Qu?n lý kho
- [ ] Backup t? ??ng
- [ ] Export Excel
- [ ] Multi-language

---

## ?? SCREENSHOTS

### Login
![Login](docs/screenshot-login.png)

### Bán hàng
![Ban Hang](docs/screenshot-banhang.png)

### Qu?n lý bàn
![Quan Ly Ban](docs/screenshot-ban.png)

### Qu?n lý món ?n
![Quan Ly Mon](docs/screenshot-mon.png)

---

## ?? CREDITS

- .NET Framework - Microsoft
- SQL Server - Microsoft
- WinForms - Microsoft

---

**Made with ?? by MingC2704**

---

**?? READY TO USE!**

Chi ti?t xem: [`START_HERE.md`](START_HERE.md)
