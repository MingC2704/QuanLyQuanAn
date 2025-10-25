# 🛠️ SETUP_MANUAL.md - Manual Database Setup

**File này chứa hướng dẫn setup database thủ công từng bước**

---

## 📖 Manual Setup Methods

### Method 1: SQL Server Management Studio (SSMS)

**Bước 1:** Mở SQL Server Management Studio

**Bước 2:** Kết nối đến server
```
Server: (localdb)\MSSQLLocalDB
Authentication: Windows Authentication
```

**Bước 3:** New Query
- Right-click Databases → New Query

**Bước 4:** Copy toàn bộ SQL code từ `Database/QuanLyQuanAn.sql`

**Bước 5:** Execute (F5)

**Bước 6:** Xem kết quả
```
✅ [PART 1] Tạo 7 bảng thành công
✅ [PART 2] Tạo 3 triggers thành công
✅ [PART 3] Insert dữ liệu mẫu thành công
✅ [PART 4] Cấp quyền thành công
```

---

### Method 2: Visual Studio SQL Server Object Explorer

**Bước 1:** Mở Visual Studio

**Bước 2:** View → SQL Server Object Explorer

**Bước 3:** Add SQL Server
- Click "Add SQL Server" button
- Server: `(localdb)\MSSQLLocalDB`
- Click Connect

**Bước 4:** Right-click → New Query

**Bước 5:** Copy SQL script từ `Database/QuanLyQuanAn.sql`

**Bước 6:** Execute

---

### Method 3: Command Line (sqlcmd)

**Bước 1:** Mở Command Prompt (Administrator)

**Bước 2:** Điều hướng
```bash
cd C:\Users\hackersike123\Source\Repos\QuanLyQuanAn
```

**Bước 3:** Chạy script
```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Database\QuanLyQuanAn.sql"
```

**Bước 4:** Kết quả
```
[PART 1] Tạo 7 bảng thành công
[PART 2] Tạo 3 triggers thành công
[PART 3] Insert dữ liệu mẫu thành công
[PART 4] Cấp quyền thành công
```

---

## 🗄️ SQL Script Structure

### PART 1: Tạo Bảng (7 tables)
```sql
- Users    -- Tài khoản người dùng
- DanhMuc            -- Danh mục món ăn
- MonAn      -- Danh sách món ăn
- Ban   -- Danh sách bàn
- KhachHang          -- Khách hàng + Tích điểm
- HoaDon       -- Hóa đơn
- ChiTietHoaDon      -- Chi tiết hóa đơn
- LichSuDiem      -- Lịch sử tích điểm
```

### PART 2: Tạo Triggers (3 triggers)
```sql
- TRG_ChiTietHoaDon_TinhThanhTien      -- Tính thành tiền tự động
- TRG_ChiTietHoaDon_CapNhatHoaDon      -- Cập nhật hóa đơn
- TRG_HoaDon_CapNhatThanhTien          -- Tính thành tiền hóa đơn
```

### PART 3: Insert Dữ Liệu Mẫu
```sql
- 4 danh mục
- 16 món ăn
- 10 bàn
- 4 khách hàng
- 3 users (admin, quanly, nhanvien1)
```

### PART 4: Cấp Quyền
```sql
- Windows Authentication (tuỳ chỉnh)
- SQL Server Authentication (QuanAnUser)
```

---

## 📋 Database Schema Diagram

```
┌─────────────────┐
│    Users        │ (Admin, QuanLy, NhanVien)
└─────────────────┘

┌─────────────────┐   ┌──────────────────┐
│    DanhMuc      │◄────────│     MonAn        │
└─────────────────┘     └──────────────────┘

┌─────────────────┐      ┌──────────────────┐
│      Ban        │◄────────│     HoaDon       │
└─────────────────┘   └────────┬─────────┘
              │
  ┌────────▼─────────┐
        │ ChiTietHoaDon    │◄─────┐
        └──────────────────┘ │
       │
┌─────────────────┐       ┌───────┴──────────┐
│   KhachHang     │◄─────────────────────────│   LichSuDiem     │
└─────────────────┘ (Tích điểm)             └──────────────────┘
```

---

## 🔑 Table Details

### Users
```
MaUser (PK)
TaiKhoan (UNIQUE)
MatKhau
HoTen
Email
SoDienThoai
VaiTro (Admin/QuanLy/NhanVien)
TrangThai
NgayTao, NgayCapNhat
```

### Ban
```
MaBan (PK)
TenBan (UNIQUE)
SoChoNgoi
TrangThai (Trống/Có khách/Đã đặt)
ViTri
GioVao
```

### MonAn
```
MaMonAn (PK)
TenMonAn
MaDanhMuc (FK)
DonGia
HinhAnh
MoTa
TrangThai (Còn/Hết)
```

### HoaDon
```
MaHoaDon (PK)
MaBan (FK)
MaKhachHang (FK)
NgayTao
TongTien
GiamGia
ThanhTien
TrangThai (Chưa thanh toán/Đã thanh toán/Đã hủy)
GhiChu
PhuongThucThanhToan
DiemSuDung
DiemTichLuy
```

### ChiTietHoaDon
```
MaChiTiet (PK)
MaHoaDon (FK)
MaMonAn (FK)
SoLuong
DonGia
ThanhTien (auto calculate)
GhiChu
ThoiGianGoi
```

### KhachHang
```
MaKhachHang (PK)
TenKhachHang
SoDienThoai (UNIQUE)
Email
DiemTichLuy
LoaiThanhVien (Đồng/Bạc/Vàng/Kim Cương)
NgayDangKy
NgaySinhNhat
GhiChu
```

### LichSuDiem
```
MaLichSu (PK)
MaKhachHang (FK)
MaHoaDon (FK)
LoaiGiaoDich
DiemThayDoi
DiemTruoc
DiemSau
NgayGiaoDich
GhiChu
```

---

## 🔒 Authentication Options

### Option 1: Windows Authentication (Recommended)
**Pros:**
- Bảo mật cao
- Không cần nhớ password
- Tích hợp với Windows

**Cons:**
- Chỉ hoạt động trên Windows
- Cần cấu hình quyền

**Connection String:**
```
Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;Trusted_Connection=true;
```

### Option 2: SQL Server Authentication
**Pros:**
- Hoạt động mọi nơi
- Linh hoạt

**Cons:**
- Cần nhớ username/password
- Ít bảo mật hơn

**Connection String:**
```
Server=(localdb)\MSSQLLocalDB;Database=QuanLyQuanAn;User Id=QuanAnUser;Password=123456;
```

**Default Credentials:**
```
Username: QuanAnUser
Password: 123456
⚠️ CHANGE THIS PASSWORD!
```

---

## ✅ Verification Steps

**Step 1:** Kiểm tra database tồn tại
```sql
SELECT name FROM sys.databases WHERE name = 'QuanLyQuanAn'
-- Result: QuanLyQuanAn
```

**Step 2:** Kiểm tra bảng
```sql
USE QuanLyQuanAn
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE'
-- Result: 8 bảng
```

**Step 3:** Kiểm tra dữ liệu
```sql
SELECT COUNT(*) FROM Ban -- Expected: 10
SELECT COUNT(*) FROM MonAn  -- Expected: 16
SELECT COUNT(*) FROM KhachHang    -- Expected: 4
SELECT COUNT(*) FROM Users        -- Expected: 3
```

**Step 4:** Test triggers
```sql
-- Insert test data
INSERT INTO HoaDon (MaBan, TongTien, GiamGia) VALUES (1, 100000, 10000)
SELECT * FROM HoaDon WHERE MaHoaDon = IDENT_CURRENT('HoaDon')
-- ThanhTien should be calculated automatically: 90000

-- Clean up
DELETE FROM HoaDon WHERE MaHoaDon = IDENT_CURRENT('HoaDon')
```

---

## 🐛 Common Issues & Solutions

### Issue 1: "Cannot connect to server"
**Solution:**
1. Check LocalDB is running: `sqllocaldb info`
2. Start LocalDB: `sqllocaldb start MSSQLLocalDB`
3. Check firewall settings

### Issue 2: "Database already exists"
**Solution:**
```sql
-- Script tự động handle điều này
-- Hoặc manual:
USE master
DROP DATABASE QuanLyQuanAn
GO
```

### Issue 3: "Login failed for user"
**Solution:**
1. Change authentication in SQL Server
2. Create new login with password
3. Check connection string spelling

### Issue 4: "Cannot drop database, still in use"
**Solution:**
```sql
USE master
ALTER DATABASE QuanLyQuanAn SET SINGLE_USER WITH ROLLBACK IMMEDIATE
DROP DATABASE QuanLyQuanAn
```

---

## 📚 Sample Queries

### Xem tất cả bàn trống
```sql
SELECT * FROM Ban WHERE TrangThai = N'Trống'
```

### Tính doanh thu theo ngày
```sql
SELECT CAST(NgayTao AS DATE) as Ngay, SUM(ThanhTien) as DoanhThu
FROM HoaDon
WHERE TrangThai = N'Đã thanh toán'
GROUP BY CAST(NgayTao AS DATE)
```

### Xem khách VIP
```sql
SELECT * FROM KhachHang 
WHERE LoaiThanhVien IN (N'Vàng', N'Kim Cương')
ORDER BY DiemTichLuy DESC
```

### Thống kê món bán chạy
```sql
SELECT TOP 10 ma.TenMonAn, SUM(ct.SoLuong) as TongSoLuong, SUM(ct.ThanhTien) as DoanhThu
FROM ChiTietHoaDon ct
JOIN MonAn ma ON ct.MaMonAn = ma.MaMonAn
GROUP BY ma.TenMonAn
ORDER BY TongSoLuong DESC
```

---

## 🎯 Next Steps

1. ✅ Choose setup method
2. ✅ Run database script
3. ✅ Verify connection
4. ✅ Update connection string in App.config
5. ✅ Build project
6. ✅ Run application
