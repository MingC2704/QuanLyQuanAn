# DA RESTORE FILES THANH CONG - CAN RELOAD PROJECT

## ? FILES DA DUOC RESTORE

```
QuanLyQuanAn.DAL\Models\
  ? Ban.cs
  ? MonAn.cs
  ? DanhMuc.cs
  ? HoaDon.cs
  ? ChiTietHoaDon.cs
  ? KhachHang.cs

QuanLyQuanAn.DAL\DAO\
  ? BanDAO.cs
  ? MonAnDAO.cs
  ? DanhMucDAO.cs
  ? HoaDonDAO.cs
  ? ChiTietHoaDonDAO.cs
  ? KhachHangDAO.cs
```

## ?? PROJECT CHUA NHAN RA FILES

Visual Studio can RELOAD PROJECT de nhan ra cac file moi restore.

## ?? CACH RELOAD PROJECT

### CACH 1: Dong va mo lai Visual Studio (DE NHAT)

```
1. Save tat ca files (Ctrl + Shift + S)
2. Close Visual Studio
3. Mo lai Visual Studio
4. Open solution: QuanLyQuanAn.sln
5. Rebuild Solution (Ctrl + Shift + B)
```

### CACH 2: Unload/Reload Project

```
1. Trong Solution Explorer
2. Click phai vao project "QuanLyQuanAn.DAL"
3. Chon "Unload Project"
4. Click phai lai vao "QuanLyQuanAn.DAL (unavailable)"
5. Chon "Reload Project"
6. Rebuild Solution
```

### CACH 3: Clean Solution

```
1. Build > Clean Solution
2. Doi 5 giay
3. Build > Rebuild Solution (Ctrl + Shift + B)
```

## ? DATABASE SAN SANG

```
Server: LAPTOP-9LR265B7\SQLEXPRESS01
Database: QuanLyQuanAn
User: admin / admin
Tables: 7 bang
Data: Da insert mau
```

## ?? SAU KHI REBUILD THANH CONG

```
1. Chay app (F5)
2. Login: admin / admin
3. Test cac chuc nang:
   - Quan ly ban
   - Quan ly mon an
   - Ban hang
   - Thanh toan
```

## ?? KIEM TRA

### Files ton tai?

```powershell
# Chay lenh nay trong PowerShell
cd C:\Users\HP\Source\Repos\QuanLyQuanAn

Write-Host "=== MODELS ===" -ForegroundColor Green
dir QuanLyQuanAn.DAL\Models\*.cs

Write-Host "`n=== DAO ===" -ForegroundColor Green  
dir QuanLyQuanAn.DAL\DAO\*.cs
```

Ket qua phai hien thi 12 files!

### Git status?

```cmd
git status
```

Khong nen thay "deleted" nua!

## ?? NEU VAN BI LOI

### Loi: "Models does not exist"

**Giai phap:**
```
1. Close Visual Studio HOAN TOAN
2. Xoa folder bin/ va obj/ trong tat ca projects
3. Mo lai Visual Studio
4. Rebuild Solution
```

### Loi: Khac

```
1. Xem log build de biet loi cu the
2. Hoac tao issue tren GitHub
```

---

**TONG KET:**
- ? Database: OK
- ? Files: DA RESTORE
- ?? Tiep theo: RELOAD PROJECT TRONG VISUAL STUDIO

**Hanh dong:** DONG VA MO LAI VISUAL STUDIO!
