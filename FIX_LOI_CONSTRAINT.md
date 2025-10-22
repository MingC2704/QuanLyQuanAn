# FIX LOI: The INSERT statement conflicted with the CHECK constraint

## LOI BAN DANG GAP:

```
The INSERT statement conflicted with the CHECK constraint 'CHK_HoaDon_TrangThai'. 
The conflict occurred in database 'QuanLyQuanAn', table 'dbo.HoaDon', column 'TrangThai'.
```

## NGUYEN NHAN:

Loi nay xay ra khi:
1. **Encoding khong dung**: Database luu gia tri voi ky tu `?` thay vi tieng Viet
2. **Code gan sai**: Gan gia tri khong co prefix `N'` truoc chuoi Unicode
3. **Constraint bi loi**: Constraint check sai encoding

## GIAI PHAP NHANH - 3 BUOC:

### BUOC 1: Chay script fix database

**CACH 1 - Dung file BAT (DE NHAT):**
```cmd
Fix-Database-Encoding.bat
```

**CACH 2 - Dung SQL Server Management Studio:**
1. Mo SSMS
2. Ket noi: `LAPTOP-9LR265B7\SQLEXPRESS01`
3. Mo file: `Fix-Database-Encoding.sql`
4. Nhan F5 de chay
5. Doi script chay xong

**CACH 3 - Command line:**
```cmd
sqlcmd -S "LAPTOP-9LR265B7\SQLEXPRESS01" -E -i "Fix-Database-Encoding.sql"
```

### BUOC 2: Rebuild solution

```
Visual Studio > Build > Rebuild Solution
```

### BUOC 3: Chay lai ung dung

```
F5 hoac Start Debugging
```

---

## CHI TIET LOI

### Cac gia tri hop le:

**HoaDon.TrangThai:**
- ? `N'Ch?a thanh toán'`
- ? `N'?ã thanh toán'`  
- ? `N'?ã h?y'`

**Ban.TrangThai:**
- ? `N'Tr?ng'`
- ? `N'Có khách'`
- ? `N'?ã ??t'`

**MonAn.TrangThai:**
- ? `N'Còn'`
- ? `N'H?t'`

**Users.VaiTro:**
- ? `N'Admin'`
- ? `N'QuanLy'`
- ? `N'NhanVien'`

### Gia tri SAI (se gay loi):

- ? `'Ch?a thanh toán'` (khong co N')
- ? `'?? thanh to?n'` (ky tu bi loi)
- ? `'Chua thanh toan'` (khong dau)

---

## SCRIPT FIX-DATABASE-ENCODING.SQL LAM GI?

Script nay se:

1. **Xoa cac constraint cu:**
   - CHK_HoaDon_TrangThai
   - CHK_Ban_TrangThai
   - CHK_MonAn_TrangThai
   - CHK_Users_VaiTro

2. **Tao lai constraints moi voi encoding dung:**
   ```sql
   CHECK (TrangThai IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y'))
   ```

3. **Cap nhat du lieu cu:**
   - Sua tat ca gia tri co dau `?`
   - Gan lai gia tri dung voi prefix `N'`

4. **Kiem tra va test:**
   - Hien thi du lieu sau khi sua
   - Test insert du lieu moi
   - Bao cao ket qua

---

## KIEM TRA SAU KHI FIX

### 1. Kiem tra constraints:

```sql
-- Xem constraints da duoc tao lai chua
SELECT 
    name AS ConstraintName,
    OBJECT_NAME(parent_object_id) AS TableName,
    definition
FROM sys.check_constraints
WHERE name LIKE 'CHK_%TrangThai'
   OR name LIKE 'CHK_%VaiTro';
```

### 2. Kiem tra du lieu:

```sql
-- Kiem tra HoaDon
SELECT DISTINCT TrangThai, COUNT(*) AS SoLuong
FROM HoaDon
GROUP BY TrangThai;

-- Kiem tra Ban
SELECT DISTINCT TrangThai, COUNT(*) AS SoLuong
FROM Ban
GROUP BY TrangThai;

-- Kiem tra MonAn
SELECT DISTINCT TrangThai, COUNT(*) AS SoLuong
FROM MonAn
GROUP BY TrangThai;
```

Ket qua PHAI KHONG co ky tu `?`.

### 3. Test insert:

```sql
-- Test insert HoaDon moi
DECLARE @MaBanTest INT = (SELECT TOP 1 MaBan FROM Ban WHERE TrangThai = N'Tr?ng');

INSERT INTO HoaDon (MaBan, NgayTao, TongTien, GiamGia, ThanhTien, TrangThai)
VALUES (@MaBanTest, GETDATE(), 0, 0, 0, N'Ch?a thanh toán');

-- Neu khong co loi thi THANH CONG!

-- Xoa du lieu test
DELETE FROM HoaDon WHERE MaHoaDon = SCOPE_IDENTITY();
```

---

## NEU VAN CON LOI

### Loi 1: "Invalid object name 'HoaDon'"

**Nguyen nhan:** Chua co database

**Giai phap:**
```cmd
Create-Database-MyServer.bat
```

### Loi 2: "Cannot drop constraint... because it does not exist"

**Nguyen nhan:** Constraint da bi xoa truoc do

**Giai phap:** Bo qua loi nay, script se tiep tuc chay

### Loi 3: "Login failed for user"

**Nguyen nhan:** Khong co quyen

**Giai phap:**
1. Chay cmd AS ADMINISTRATOR
2. Hoac them user vao SQL Server Admin

### Loi 4: Van bi loi khi insert

**Kiem tra:**
```sql
-- Xem chinh xac gia tri dang co trong constraint
SELECT definition 
FROM sys.check_constraints 
WHERE name = 'CHK_HoaDon_TrangThai';
```

Ket qua PHAI co:
```
([TrangThai]=N'Ch?a thanh toán' OR [TrangThai]=N'?ã thanh toán' OR [TrangThai]=N'?ã h?y')
```

---

## TAI SAO CAN PREFIX N' ?

SQL Server luu Unicode theo 2 cach:

| Type | Encoding | Vi du |
|------|----------|-------|
| `VARCHAR` | ASCII | 'Hello' |
| `NVARCHAR` | Unicode | N'Xin chào' |

Neu khong co `N'` truoc chuoi tieng Viet:
- SQL Server convert sang ASCII
- Ky tu tieng Viet thanh `?`
- Vi du: `'Ch?a thanh toán'` -> `'?? thanh to?n'`

Nen LUON dung `N'...'` cho chuoi tieng Viet!

---

## CODE CAN CHINH SUA

Sau khi fix database, dam bao code cung dung:

### C#:
```csharp
// SAI:
hoaDon.TrangThai = "Ch?a thanh toán";

// DUNG:
hoaDon.TrangThai = "Ch?a thanh toán"; // OK vi C# tu dong xu ly Unicode
```

### SQL trong code:
```csharp
// SAI:
string query = "UPDATE HoaDon SET TrangThai = 'Ch?a thanh toán'";

// DUNG:
string query = "UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán'";
```

### SQL Parameter (DUNG):
```csharp
// NAY OK - SQL Parameter tu dong xu ly Unicode
SqlParameter param = new SqlParameter("@TrangThai", "Ch?a thanh toán");
```

---

## TOM TAT

1. **Chay:** `Fix-Database-Encoding.bat`
2. **Rebuild** solution
3. **Test** lai chuc nang ban hang
4. **Kiem tra** khong con ky tu `?`

---

**Thoi gian sua:** 2-3 phut

**Yeu cau:** SQL Server phai dang chay

**Lien he:** Neu van con loi, tao issue tren GitHub

---

**File lien quan:**
- `Fix-Database-Encoding.sql` - Script sua loi
- `Fix-Database-Encoding.bat` - Chay tu dong
- `Database_QuanLyQuanAn.sql` - Script tao database goc
