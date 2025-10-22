# SUA LOI: MA BAN/MON AN VA MAU BAN

## ? DA SUA

### 1. **Ma ban/mon an khong bi vo hieu hoa khi them moi**

#### Truoc:
- txtMaBan va txtMaMonAn co the nhap duoc khi them moi
- Gay nhiem lan khi user tu nhap ma

#### Sau:
- ? txtMaBan.Enabled = false khi them moi
- ? txtMaMonAn.Enabled = false khi them moi
- ? Chi hien thi ma khi chon item tu DataGridView
- ? Khong cho phep sua ma

**Files da sua:**
- `QuanLyQuanAn.GUI\FormQLBAN.cs`
- `QuanLyQuanAn.GUI\FormQLMonAn.cs`

---

### 2. **Mau ban sai - Tat ca ban deu mau do (Co khach)**

#### Truoc:
- Tat ca ban hien thi mau do
- Khong phan biet duoc ban nao trong, ban nao dang su dung

#### Sau:
- ? Mau **TRANG** = Ban **Trong**
- ? Mau **XANH LA** = Ban **Co khach**
- ? Mau **VANG** = Ban **Da dat**
- ? Them vien cho button de de nhin

**File da sua:**
- `QuanLyQuanAn.GUI\FormBanHang.cs`

**Chi tiet:**
```csharp
if (ban.TrangThai == "Tr?ng")
    btnBan.BackColor = Color.White; // Trang
else if (ban.TrangThai == "Có khách")
    btnBan.BackColor = Color.FromArgb(144, 238, 144); // Xanh la nhat
else if (ban.TrangThai == "?ã ??t")
    btnBan.BackColor = Color.LightYellow; // Vang
```

---

## ?? CACH SU DUNG

### BUOC 1: Chay script fix database (Neu chua chay)
```cmd
Fix-Database-Encoding.bat
```

### BUOC 2: Reset trang thai ban ve "Trong"
```cmd
Reset-Ban-Status.bat
```

Script nay se:
- Reset tat ca ban ve trang thai "Trong"
- Xoa gio vao
- Huy cac hoa don chua thanh toan

### BUOC 3: Rebuild solution
```
Visual Studio > Build > Rebuild Solution
```

### BUOC 4: Test
```
F5 > Mo form Ban Hang
```

Kiem tra:
- Tat ca ban phai mau **TRANG** (Trong)
- Mo form Quan Ly Ban: txtMaBan bi vo hieu hoa
- Mo form Quan Ly Mon An: txtMaMonAn bi vo hieu hoa

---

## ?? MAU BAN

| Trang thai | Mau sac | Ma mau |
|-----------|---------|--------|
| **Trong** | Trang | Color.White |
| **Co khach** | Xanh la nhat | Color.FromArgb(144, 238, 144) |
| **Da dat** | Vang | Color.LightYellow |

---

## ?? NEU VAN BI LOI

### Loi 1: Tat ca ban van mau do

**Nguyen nhan:** Database chua cap nhat trang thai

**Giai phap:**
```cmd
Reset-Ban-Status.bat
```

### Loi 2: txtMaBan van nhap duoc

**Nguyen nhan:** Code chua duoc compile

**Giai phap:**
```
Rebuild solution
```

### Loi 3: Ban "Co khach" nhung hoa don da thanh toan

**Nguyen nhan:** Trang thai ban chua duoc cap nhat sau thanh toan

**Giai phap:** Chay script:
```sql
-- Manual fix trong SSMS
UPDATE Ban 
SET TrangThai = N'Tr?ng', GioVao = NULL
WHERE MaBan IN (
    SELECT DISTINCT b.MaBan 
    FROM Ban b
    LEFT JOIN HoaDon h ON b.MaBan = h.MaBan AND h.TrangThai = N'Ch?a thanh toán'
    WHERE h.MaHoaDon IS NULL
);
```

---

## ? KIEM TRA

### 1. Form Quan Ly Ban:
- [ ] Click button "Them": txtMaBan bi vo hieu hoa (khong nhap duoc)
- [ ] Chon 1 ban tu grid: txtMaBan hien thi ma nhung van bi vo hieu hoa
- [ ] Click button "Sua": Chi sua duoc ten, so cho ngoi, vi tri, trang thai

### 2. Form Quan Ly Mon An:
- [ ] Click button "Them": txtMaMonAn bi vo hieu hoa
- [ ] Chon 1 mon tu grid: txtMaMonAn hien thi ma nhung bi vo hieu hoa
- [ ] Click button "Sua": Chi sua duoc ten, danh muc, gia, mo ta, hinh anh

### 3. Form Ban Hang:
- [ ] Ban "Trong": Mau TRANG
- [ ] Chon ban > Order mon: Ban chuyen sang mau XANH LA
- [ ] Thanh toan xong: Ban chuyen ve mau TRANG

---

## ?? LUU Y

### Khi them ban moi:
1. Khong can nhap ma ban (tu dong tang)
2. Chi nhap: Ten ban, So cho ngoi, Vi tri, Trang thai
3. Trang thai mac dinh: "Trong"

### Khi them mon moi:
1. Khong can nhap ma mon (tu dong tang)
2. Chi nhap: Ten mon, Danh muc, Gia, Mo ta, Hinh anh, Trang thai
3. Trang thai mac dinh: "Con"

---

## ?? SCREENSHOT

### Truoc khi sua:
```
[Ban 01]  [Ban 02]  [Ban 03]
MAU DO    MAU DO    MAU DO
(Sai)     (Sai)     (Sai)
```

### Sau khi sua:
```
[Ban 01]  [Ban 02]  [Ban 03]
MAU TRANG MAU TRANG MAU XANH
(Trong)   (Trong)   (Co khach)
```

---

**Phien ban**: 1.2.2
**Build**: Thanh cong ?
**Trang thai**: San sang su dung
