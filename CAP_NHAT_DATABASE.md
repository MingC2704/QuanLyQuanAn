# H??NG D?N C?P NH?T DATABASE (Có b?ng Users)

## ?? L?U Ý QUAN TR?NG
Database ?ã ???c c?p nh?t ?? thêm b?ng **Users** ?? l?u tài kho?n và m?t kh?u. B?n c?n ch?y l?i script SQL ?? c?p nh?t database.

## ?? Cách c?p nh?t

### Ph??ng pháp 1: Ch?y script SQL (Khuy?n ngh?)

1. **M? SQL Server Management Studio (SSMS)**

2. **Ch?y file `Database_QuanLyQuanAn.sql`**
   - File này s? t? ??ng xóa database c? và t?o m?i
   - T?t c? d? li?u c? s? b? m?t
   - D? li?u m?u m?i s? ???c thêm vào

3. **Ki?m tra k?t qu?**
   ```sql
   USE QuanLyQuanAn;
   SELECT * FROM Users;
   ```

### Ph??ng pháp 2: Thêm b?ng Users vào database hi?n có

N?u b?n mu?n gi? d? li?u c?, ch?y script sau:

```sql
USE QuanLyQuanAn;
GO

-- T?o b?ng Users
CREATE TABLE Users
(
    MaUser INT IDENTITY(1,1) PRIMARY KEY,
    TaiKhoan NVARCHAR(50) NOT NULL,
    MatKhau NVARCHAR(255) NOT NULL,
    HoTen NVARCHAR(200) NULL,
    Email NVARCHAR(100) NULL,
    SoDienThoai NVARCHAR(15) NULL,
    VaiTro NVARCHAR(50) DEFAULT N'NhanVien',
    TrangThai BIT DEFAULT 1,
    NgayTao DATETIME DEFAULT GETDATE(),
    NgayCapNhat DATETIME DEFAULT GETDATE(),
    CONSTRAINT UQ_Users_TaiKhoan UNIQUE(TaiKhoan),
    CONSTRAINT CHK_Users_VaiTro CHECK (VaiTro IN (N'Admin', N'QuanLy', N'NhanVien'))
);
GO

-- Thêm d? li?u m?u
INSERT INTO Users (TaiKhoan, MatKhau, HoTen, Email, VaiTro, TrangThai) VALUES
(N'admin', N'admin', N'Qu?n Tr? Viên', N'admin@quanan.com', N'Admin', 1),
(N'quanly', N'quanly123', N'Nguy?n V?n Qu?n Lý', N'quanly@quanan.com', N'QuanLy', 1),
(N'nhanvien1', N'nhanvien123', N'Tr?n Th? Thu', N'nhanvien1@quanan.com', N'NhanVien', 1);
GO
```

## ?? C?u trúc b?ng Users

| C?t | Ki?u d? li?u | Mô t? |
|-----|--------------|-------|
| MaUser | INT | Mã user (Primary Key, Identity) |
| TaiKhoan | NVARCHAR(50) | Tên ??ng nh?p (Unique) |
| MatKhau | NVARCHAR(255) | M?t kh?u |
| HoTen | NVARCHAR(200) | H? tên ng??i dùng |
| Email | NVARCHAR(100) | Email |
| SoDienThoai | NVARCHAR(15) | S? ?i?n tho?i |
| VaiTro | NVARCHAR(50) | Vai trò (Admin, QuanLy, NhanVien) |
| TrangThai | BIT | Tr?ng thái ho?t ??ng (1: Active, 0: Locked) |
| NgayTao | DATETIME | Ngày t?o tài kho?n |
| NgayCapNhat | DATETIME | Ngày c?p nh?t cu?i |

## ?? Tài kho?n m?u

### Tài kho?n Admin
- **Tài kho?n**: `admin`
- **M?t kh?u**: `admin`
- **Vai trò**: Admin

### Tài kho?n Qu?n Lý
- **Tài kho?n**: `quanly`
- **M?t kh?u**: `quanly123`
- **Vai trò**: QuanLy

### Tài kho?n Nhân Viên
- **Tài kho?n**: `nhanvien1`
- **M?t kh?u**: `nhanvien123`
- **Vai trò**: NhanVien

## ?? Ch?c n?ng m?i

### 1. ??ng ký tài kho?n
- Ng??i dùng có th? t? ??ng ký tài kho?n m?i
- Thông tin yêu c?u:
  - Tài kho?n (*)
  - M?t kh?u (*)
  - Xác nh?n m?t kh?u (*)
  - H? tên
  - Email
  - S? ?i?n tho?i

### 2. ??ng nh?p
- ??ng nh?p b?ng tài kho?n/m?t kh?u t? database
- Không còn hardcode admin/admin
- Ki?m tra tr?ng thái tài kho?n (khóa/m? khóa)

### 3. Qu?n lý phiên làm vi?c
- L?u thông tin ng??i dùng hi?n t?i
- Có th? phân quy?n theo vai trò (Admin/QuanLy/NhanVien)

## ?? B?o m?t

**L?u ý:** Hi?n t?i m?t kh?u ?ang ???c l?u d?ng plaintext (không mã hóa). Trong môi tr??ng production, b?n nên:

1. Mã hóa m?t kh?u b?ng MD5, SHA256 ho?c bcrypt
2. S? d?ng HTTPS
3. Thêm captcha ?? ch?ng brute force
4. Thêm ch?c n?ng quên m?t kh?u

### Ví d? mã hóa MD5 (cho tham kh?o):

```csharp
using System.Security.Cryptography;
using System.Text;

public static string MD5Hash(string input)
{
    using (MD5 md5 = MD5.Create())
    {
        byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < data.Length; i++)
        {
            builder.Append(data[i].ToString("x2"));
        }
        return builder.ToString();
    }
}
```

## ? Ki?m tra sau khi c?p nh?t

1. **Ki?m tra b?ng Users ?ã t?n t?i:**
   ```sql
   SELECT * FROM INFORMATION_SCHEMA.TABLES 
   WHERE TABLE_NAME = 'Users';
   ```

2. **Ki?m tra d? li?u:**
   ```sql
   SELECT MaUser, TaiKhoan, HoTen, VaiTro, TrangThai 
   FROM Users;
   ```

3. **Test ??ng nh?p:**
   - Ch?y ?ng d?ng
   - ??ng nh?p v?i admin/admin
   - Ho?c ??ng ký tài kho?n m?i

## ?? X? lý l?i

### L?i: "Invalid object name 'Users'"
**Nguyên nhân:** B?ng Users ch?a ???c t?o

**Gi?i pháp:** Ch?y l?i script t?o b?ng Users ? trên

### L?i: "Violation of UNIQUE KEY constraint 'UQ_Users_TaiKhoan'"
**Nguyên nhân:** Tài kho?n ?ã t?n t?i

**Gi?i pháp:** Ch?n tài kho?n khác ho?c xóa tài kho?n c?

### L?i: "Login failed for user"
**Nguyên nhân:** Connection string không ?úng

**Gi?i pháp:** Ki?m tra l?i connection string trong App.config

## ?? H? tr?

N?u g?p v?n ??, vui lòng:
1. Ki?m tra l?i các b??c cài ??t
2. Ki?m tra SQL Server ?ã ch?y
3. Ki?m tra connection string
4. Liên h? ??i phát tri?n

---

**Phiên b?n**: 1.1  
**Ngày c?p nh?t**: 2024  
**Thay ??i chính**: Thêm b?ng Users và ch?c n?ng ??ng ký/??ng nh?p
