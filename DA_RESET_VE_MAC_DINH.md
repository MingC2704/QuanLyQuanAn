# ? DA RESET TAT CA VE TRANG THAI BAN DAU!

## ?? THANH CONG!

### ? KET QUA

```
? Tat ca ban: "Tr?ng" (12 ban)
? Gio vao: NULL (tat ca)
? Hoa don: 0
? Chi tiet hoa don: 0
? Constraint: Da tao lai dung
```

---

## ?? CHI TIET

### Truoc khi reset:
```
- Bàn 04 -> Bàn 12: Có khách
- Bàn VIP 1, VIP 2: Có khách
- Gi? vào: 21/10/2025 22:53, 22:54
- 12 hóa ??n t?n t?i
```

### Sau khi reset:
```
- T?T C? 12 bàn: Tr?ng
- Gi? vào: NULL
- Hóa ??n: 0
- Chi ti?t: 0
```

---

## ?? CHAY APP NGAY

### F5 hoac Start Debugging

### Kiem tra:

#### 1. Quan Ly Ban
- [ ] Menu: Chuc Nang > Quan Ly Ban
- [ ] Tat ca ban hien thi: "Tr?ng"
- [ ] Gio vao: Trong (NULL)

#### 2. Ban Hang
- [ ] Menu: Ban Hang
- [ ] Tab "Ban": Tat ca ban MAU TRANG
- [ ] Click chon ban -> Tao hoa don moi
- [ ] Order mon -> Thanh cong

---

## ?? LENH DA CHAY

```sql
-- 1. Drop constraint
ALTER TABLE Ban DROP CONSTRAINT CHK_Ban_TrangThai;

-- 2. Xoa chi tiet hoa don
DELETE FROM ChiTietHoaDon;

-- 3. Xoa hoa don
DELETE FROM HoaDon;

-- 4. Reset ban
UPDATE Ban SET 
    TrangThai = N'Tr?ng', 
    GioVao = NULL;

-- 5. Tao lai constraint
ALTER TABLE Ban ADD CONSTRAINT CHK_Ban_TrangThai 
CHECK (TrangThai IN (N'Tr?ng', N'Có khách', N'?ã ??t'));
```

**Ket qua:** SUCCESS ?

---

## ?? CHAY LAI NEU CAN

### Cach 1: Chay BAT file

```cmd
Reset-All-To-Default.bat
```

### Cach 2: Chay SQL truc tiep

```cmd
sqlcmd -S "LAPTOP-9LR265B7\SQLEXPRESS01" -E -i "Reset-All-To-Default.sql"
```

### Cach 3: Chay lenh nhanh

```sql
ALTER TABLE Ban DROP CONSTRAINT CHK_Ban_TrangThai;
DELETE FROM ChiTietHoaDon;
DELETE FROM HoaDon;
UPDATE Ban SET TrangThai = N'Tr?ng', GioVao = NULL;
ALTER TABLE Ban ADD CONSTRAINT CHK_Ban_TrangThai 
CHECK (TrangThai IN (N'Tr?ng', N'Có khách', N'?ã ??t'));
```

---

## ?? FILES DA TAO

1. ? `Reset-All-To-Default.sql` - Script SQL
2. ? `Reset-All-To-Default.bat` - Script tu dong
3. ? `DA_RESET_VE_MAC_DINH.md` - File nay

---

## ?? LUU Y

### Khi nao can reset?

- Sau khi test
- Truoc khi demo
- Khi muon bat dau lai tu dau
- Khi co qua nhieu hoa don cu

### Du lieu nao bi xoa?

```
? Bi xoa:
  - Hoa don
  - Chi tiet hoa don
  - Gio vao cua ban

? GIU NGUYEN:
  - Danh sach ban
  - Danh sach mon an
  - Danh muc
  - Users
```

---

## ?? TEST APP

### 1. Chay app (F5)

### 2. Test Ban Hang:
```
1. Menu: Ban Hang
2. Chon ban (mau trang)
3. Hien thi: [Ban XX]
4. Tab "Mon An" > Chon danh muc
5. Order mon
6. DataGridView hien thi mon
7. Thanh toan -> OK
8. Ban chuyen ve mau trang
```

### 3. Test Quan Ly Ban:
```
1. Menu: Chuc Nang > Quan Ly Ban
2. Tat ca ban: Trang thai = "Tr?ng"
3. Sua ban -> OK
4. Them ban moi -> OK
```

---

## ?? KIEM TRA DATABASE

### Trong SSMS hoac sqlcmd:

```sql
USE QuanLyQuanAn;

-- Xem tat ca ban
SELECT TenBan, TrangThai, GioVao 
FROM Ban 
ORDER BY MaBan;

-- Ket qua mong doi:
-- Tat ca: TrangThai = "Tr?ng", GioVao = NULL

-- Xem hoa don
SELECT COUNT(*) AS SoHoaDon FROM HoaDon;
-- Ket qua mong doi: 0

-- Xem chi tiet
SELECT COUNT(*) AS SoChiTiet FROM ChiTietHoaDon;
-- Ket qua mong doi: 0
```

---

## ? CHECKLIST

- [x] Xoa chi tiet hoa don
- [x] Xoa hoa don
- [x] Reset ban ve "Tr?ng"
- [x] Xoa gio vao
- [x] Tao lai constraint
- [x] Test query - OK
- [ ] Test app - CAN USER TEST

---

## ?? KET LUAN

### TAT CA DA SAN SANG!

```
Ban ? + Hoa don ? + Reset ? = MAC DINH! ??
```

### HANH DONG TIEP THEO:

```
1. F5 (Chay app)
2. Test ban hang
3. Test quan ly ban
4. Enjoy! ??
```

---

## ?? HO TRO

### Neu can reset lai:

```cmd
Reset-All-To-Default.bat
```

### Neu van con ban "Có khách":

Chay lenh SQL:
```sql
UPDATE Ban SET TrangThai = N'Tr?ng', GioVao = NULL;
```

---

**?? HOAN THANH! APP DA SAN SANG TU DAU!** ??

**Phien ban:** 1.3.6 - RESET TO DEFAULT
**Ngay:** 2024
**Trang thai:** ? **MAC DINH!**

---

**? Chay app va bat dau su dung! ?**
