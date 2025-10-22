# H??NG D?N S? D?NG PH?N M?M QU?N LÝ QUÁN ?N

## ?? Gi?i thi?u
Ph?n m?m Qu?n Lý Quán ?n là ?ng d?ng desktop ???c phát tri?n b?ng C# Windows Forms, giúp qu?n lý ho?t ??ng kinh doanh quán ?n m?t cách hi?u qu?.

## ?? Yêu c?u h? th?ng
- **H? ?i?u hành**: Windows 7 tr? lên
- **.NET Framework**: 4.7.2
- **SQL Server**: 2012 tr? lên (ho?c SQL Server Express)
- **RAM**: T?i thi?u 2GB
- **Dung l??ng**: 100MB tr?ng

## ?? Cài ??t

### B??c 1: Cài ??t Database
1. M? SQL Server Management Studio (SSMS)
2. Ch?y file `Database_QuanLyQuanAn.sql` ?? t?o database
3. Database s? t? ??ng t?o các b?ng và d? li?u m?u

**Ho?c s? d?ng script nhanh:**
```bash
# Ch?y file batch
Create-Database.bat

# Ho?c PowerShell
.\Deploy-Database.ps1
```

### B??c 2: C?u hình k?t n?i
M? file `App.config` trong th? m?c `QuanLyQuanAn.GUI` và c?p nh?t connection string:

```xml
<connectionStrings>
  <add name="QuanLyQuanAnDB" 
       connectionString="Data Source=TÊN_SERVER;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
       providerName="System.Data.SqlClient"/>
</connectionStrings>
```

**Ví d?:**
- N?u dùng SQL Server Express: `Data Source=.\SQLEXPRESS;...`
- N?u dùng LocalDB: `Data Source=(localdb)\MSSQLLocalDB;...`

### B??c 3: Build và ch?y
1. M? solution trong Visual Studio
2. Build solution (Ctrl + Shift + B)
3. Ch?y ?ng d?ng (F5)

## ?? ??ng nh?p

### Tài kho?n demo
- **Tài kho?n**: `admin`
- **M?t kh?u**: `admin`

## ?? H??ng d?n s? d?ng các ch?c n?ng

### 1. ??? BÁN HÀNG (FormBanHang)

#### Quy trình bán hàng:
1. **Ch?n bàn**
   - Click vào bàn c?n ph?c v? ? tab "Bàn"
   - Bàn xanh: Tr?ng
   - Bàn ??: Có khách
   - Bàn vàng: ?ã ??t

2. **Thêm món**
   - Chuy?n sang tab "Món ?n"
   - Click vào danh m?c món (Khai V?, Món Chính, ?? U?ng...)
   - Ch?n món c?n order
   - Nh?p s? l??ng
   - Món s? t? ??ng thêm vào hóa ??n

3. **Qu?n lý order**
   - Xem danh sách món ?ã order ? b?ng bên ph?i
   - Có th? xóa ho?c s?a s? l??ng món

4. **Thanh toán**
   - Click nút "Thanh toán"
   - Ch?n hình th?c thanh toán (Ti?n m?t/Chuy?n kho?n)
   - Áp d?ng gi?m giá n?u có
   - Xác nh?n thanh toán

### 2. ?? QU?N LÝ MÓN ?N (FormQLMonAn)

#### Thêm món m?i:
1. Nh?p thông tin món:
   - Tên món ?n (b?t bu?c)
   - Ch?n danh m?c
   - ??n giá (VN?)
   - Mô t?
   - Tr?ng thái (Còn/H?t)

2. Click nút **"Thêm"**

#### S?a món:
1. Click ch?n món c?n s?a trong b?ng
2. Thông tin t? ??ng hi?n th? ? form bên trái
3. Ch?nh s?a thông tin c?n thi?t
4. Click nút **"S?a"**

#### Xóa món:
1. Click ch?n món c?n xóa
2. Click nút **"Xóa"**
3. Xác nh?n xóa

**L?u ý:** Không th? xóa món ?ã có trong hóa ??n

#### Tìm ki?m món:
- Nh?p tên món vào ô tìm ki?m
- Click **"Tìm ki?m"** ho?c Enter

### 3. ?? QU?N LÝ BÀN (FormQLBAN)

#### Thêm bàn m?i:
1. Nh?p thông tin:
   - Tên bàn (VD: Bàn 01, Bàn VIP 1...)
   - S? ch? ng?i
   - V? trí (VD: T?ng 1, Phòng riêng...)
   - Tr?ng thái

2. Click nút **"Thêm"**

#### S?a thông tin bàn:
1. Click ch?n bàn c?n s?a
2. C?p nh?t thông tin
3. Click **"S?a"**

#### Xóa bàn:
- Ch? có th? xóa bàn ?ang **Tr?ng**
- Không th? xóa bàn ?ang có khách ho?c ?ã ??t

### 4. ?? TH?NG KÊ (?ang phát tri?n)

Ch?c n?ng th?ng kê s? bao g?m:
- Doanh thu theo ngày/tháng/n?m
- Món bán ch?y nh?t
- Báo cáo chi ti?t hóa ??n
- Bi?u ?? th?ng kê

## ??? C?u trúc Database

### Các b?ng chính:

1. **DanhMuc**: Danh m?c món ?n
   - MaDanhMuc (PK)
   - TenDanhMuc
   - MauSac
   - MoTa

2. **MonAn**: Thông tin món ?n
   - MaMonAn (PK)
   - TenMonAn
   - MaDanhMuc (FK)
   - DonGia
   - HinhAnh
   - MoTa
   - TrangThai

3. **Ban**: Thông tin bàn
   - MaBan (PK)
   - TenBan
   - SoChoNgoi
   - TrangThai
   - ViTri
   - GioVao

4. **HoaDon**: Hóa ??n
   - MaHoaDon (PK)
   - MaBan (FK)
   - MaKhachHang (FK)
   - NgayTao
   - TongTien
   - GiamGia
   - ThanhTien
   - TrangThai
   - PhuongThucThanhToan

5. **ChiTietHoaDon**: Chi ti?t t?ng món trong hóa ??n
   - MaChiTiet (PK)
   - MaHoaDon (FK)
   - MaMonAn (FK)
   - SoLuong
   - DonGia
   - ThanhTien
   - GhiChu
   - ThoiGianGoi

6. **KhachHang**: Thông tin khách hàng
   - MaKhachHang (PK)
   - TenKhachHang
   - SoDienThoai
   - Email
   - DiaChi
   - DiemTichLuy

## ?? M?o s? d?ng

### Phím t?t:
- **Enter** trong FormLogin: ??ng nh?p
- **F5**: Refresh d? li?u
- **ESC**: ?óng form hi?n t?i

### Workflow khuy?n ngh?:
1. **??u ca**: 
   - Ki?m tra tr?ng thái bàn
   - C?p nh?t menu món ?n (món h?t hàng)

2. **Trong ca**:
   - S? d?ng ch?c n?ng Bán Hàng
   - Theo dõi các bàn ?ang có khách

3. **Cu?i ca**:
   - Ki?m tra hóa ??n ch?a thanh toán
   - Xem th?ng kê doanh thu

## ?? X? lý l?i th??ng g?p

### 1. L?i k?t n?i database
**Tri?u ch?ng:** "Cannot open database" ho?c "Login failed"

**Gi?i pháp:**
- Ki?m tra SQL Server ?ã ch?y ch?a
- Ki?m tra tên server trong connection string
- ??m b?o database `QuanLyQuanAn` ?ã ???c t?o

### 2. L?i không tìm th?y b?ng
**Tri?u ch?ng:** "Invalid object name 'Ban'" ho?c "Invalid object name 'MonAn'"

**Gi?i pháp:**
- Ch?y l?i script `Database_QuanLyQuanAn.sql`
- Ki?m tra database ?úng tên `QuanLyQuanAn`

### 3. L?i quy?n truy c?p
**Tri?u ch?ng:** "The user does not have permission"

**Gi?i pháp:**
- S? d?ng tài kho?n có quy?n sysadmin
- Ho?c c?p quy?n cho user: `db_owner` cho database `QuanLyQuanAn`

### 4. Không thêm ???c món vào hóa ??n
**Gi?i pháp:**
- ??m b?o ?ã ch?n bàn tr??c
- Ki?m tra món ?n có tr?ng thái "Còn"
- Ki?m tra danh m?c món có t?n t?i

## ?? C?u hình nâng cao

### Backup Database
```sql
BACKUP DATABASE QuanLyQuanAn 
TO DISK = 'D:\Backup\QuanLyQuanAn.bak'
WITH FORMAT;
```

### Restore Database
```sql
RESTORE DATABASE QuanLyQuanAn 
FROM DISK = 'D:\Backup\QuanLyQuanAn.bak'
WITH REPLACE;
```

### Thêm Stored Procedures có s?n:
- `SP_GetBanVaHoaDon`: L?y thông tin bàn và hóa ??n
- `SP_BaoCaoDoanhThu`: Báo cáo doanh thu theo kho?ng th?i gian
- `SP_MonBanChay`: Top món bán ch?y

## ?? H? tr?

N?u g?p v?n ??, vui lòng:
1. Ki?m tra l?i h??ng d?n cài ??t
2. Xem ph?n x? lý l?i
3. Liên h? ??i phát tri?n

## ?? Ghi chú
- D? li?u m?u ?ã ???c thêm s?n (12 bàn, 22 món ?n, 5 danh m?c)
- Tài kho?n admin/admin ch? ?? demo, c?n thay ??i trong môi tr??ng production
- Nên backup database ??nh k?

## ?? Ki?n trúc ph?n m?m

**3-Layer Architecture:**
- **GUI Layer** (Presentation): Giao di?n ng??i dùng
- **BUS Layer** (Business Logic): X? lý nghi?p v?
- **DAL Layer** (Data Access): Truy xu?t d? li?u

---

**Phiên b?n**: 1.0  
**Ngày c?p nh?t**: 2024  
**Phát tri?n b?i**: Nhóm phát tri?n Qu?n Lý Quán ?n
