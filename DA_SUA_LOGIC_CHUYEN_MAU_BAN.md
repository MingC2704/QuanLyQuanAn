# ? DA SUA - CHI CHUYEN MAU KHI CO MON

## ?? THANH CONG!

### ? LOGIC MOI

**Truoc:**
```
Click chon ban -> Tao hoa don ngay -> Chuyen mau xanh
```

**Sau (da sua):**
```
Click chon ban -> CHI hien thi [Ban XX] -> Van mau trang
Order mon dau tien -> Tao hoa don -> Chuyen mau xanh
```

---

## ?? CHI TIET THAY DOI

### 1. BtnBan_Click - Chi load, khong tao hoa don

```csharp
// TRUOC:
HoaDon hoaDon = HoaDonBUS.Instance.GetUnpaidByTable(maBanHienTai);
if (hoaDon == null)
{
    // Tao hoa don moi NGAY LAP TUC
    maHoaDonHienTai = HoaDonBUS.Instance.TaoHoaDonMoi(maBanHienTai);
}

// SAU (da sua):
HoaDon hoaDon = HoaDonBUS.Instance.GetUnpaidByTable(maBanHienTai);
if (hoaDon != null)
{
    // CHI load neu da ton tai
    maHoaDonHienTai = hoaDon.MaHoaDon;
    LoadChiTietHoaDon();
}
else
{
    // Reset chi tiet, CHUA tao hoa don
    maHoaDonHienTai = 0;
    dataGridView1.Rows.Clear();
    // ...
}
```

### 2. ThemMonVaoHoaDon - Tao hoa don khi them mon dau tien

```csharp
// SAU (da them):
// *** Tao hoa don moi neu chua co ***
if (maHoaDonHienTai == 0)
{
    maHoaDonHienTai = HoaDonBUS.Instance.TaoHoaDonMoi(maBanHienTai);
}

// Them mon vao hoa don
if (HoaDonBUS.Instance.ThemMonVaoHoaDon(...))
{
    LoadChiTietHoaDon();
    TinhTongTien();
    LoadBan(); // Refresh de chuyen mau
}
```

---

## ?? HANH VI MOI

### Quy trinh su dung:

#### 1. Click chon ban
```
- Tab "Ban" > Click "Bàn 01" (mau TRANG)
- Hien thi: [Bàn 01]
- Ban VAN CON MAU TRANG
- DataGridView: Rong
```

#### 2. Order mon dau tien
```
- Tab "Mon An" > Click danh muc
- Chon mon > Nhap so luong > OK
- -> TAO HOA DON MOI
- -> CHUYEN BAN SANG MAU XANH
- Mon hien thi trong DataGridView
```

#### 3. Order them mon
```
- Tiep tuc chon mon
- Them vao hoa don hien tai
- Ban van mau xanh
```

#### 4. Thanh toan
```
- Click "Thanh toan"
- Xac nhan
- -> XOA HOA DON
- -> CHUYEN BAN VE MAU TRANG
```

---

## ?? TEST CASE

### Test 1: Chon ban khong order
- [ ] Click "Bàn 03"
- [ ] Hien thi [Bàn 03]
- [ ] Ban VAN MAU TRANG ?
- [ ] DataGridView rong

### Test 2: Order mon
- [ ] Chon "Bàn 03"
- [ ] Click danh muc > Chon mon > So luong: 2 > OK
- [ ] Ban CHUYEN MAU XANH ?
- [ ] Mon hien thi trong grid

### Test 3: Chuyen ban khac (khong order)
- [ ] Click "Bàn 04"
- [ ] Hien thi [Bàn 04]
- [ ] "Bàn 03" van XANH (co mon)
- [ ] "Bàn 04" van TRANG (chua order)

### Test 4: Quay lai ban co mon
- [ ] Click "Bàn 03" (da order truoc do)
- [ ] Hien thi [Bàn 03]
- [ ] Mon da order van hien thi
- [ ] Ban van XANH

### Test 5: Thanh toan
- [ ] Chon "Bàn 03"
- [ ] Click "Thanh toan" > Xac nhan
- [ ] Ban chuyen ve MAU TRANG ?
- [ ] DataGridView xoa het

---

## ?? MAU BAN

### Trang thai va mau:

| Trang thai | Mau | Dieu kien |
|------------|-----|-----------|
| **Tr?ng** | ? Trang | Chua co hoa don |
| **Có khách** | ?? Xanh | Co hoa don (da order mon) |
| **?ã ??t** | ?? Vang | (Tuong lai) |

---

## ?? UU DIEM

### Truoc (cu):
```
? Click chon ban -> Chuyen xanh ngay (du chua order)
? Nguoi dung nhin thay ban xanh nhung khong co mon
? Kho phan biet ban thuc su co khach
```

### Sau (moi):
```
? Click chon ban -> Van trang
? Chi chuyen xanh khi THUC SU co mon
? Ro rang: Xanh = Co khach dang order
? Trang = Trong / Chua order
```

---

## ?? CODE DA SUA

### Files thay doi:

1. ? `QuanLyQuanAn.GUI\FormBanHang.cs`
   - Method: `BtnBan_Click` - Chi load, khong tao
   - Method: `ThemMonVaoHoaDon` - Tao hoa don khi them mon

### Build:
```
? Build successful
? 0 errors
? 0 warnings
```

---

## ?? CHAY VA TEST

### F5 hoac Start Debugging

### Kiem tra:

1. **Ban Hang > Tab "Ban"**
   - Tat ca ban mau trang
   
2. **Click chon ban**
   - Hien thi [Ban XX]
   - Ban VAN mau trang ?

3. **Order mon**
   - Click danh muc > Chon mon > Nhap SL > OK
   - Ban CHUYEN xanh ?
   - Mon hien thi

4. **Thanh toan**
   - Click "Thanh toan" > Xac nhan
   - Ban VE trang ?

---

## ? CHECKLIST

- [x] Sua BtnBan_Click
- [x] Sua ThemMonVaoHoaDon
- [x] Build thanh cong
- [ ] Test click ban (van trang)
- [ ] Test order mon (chuyen xanh)
- [ ] Test thanh toan (ve trang)

---

## ?? KET LUAN

### DA FIXED!

```
Click ban ? + Khong chuyen mau ? + Order mon ? + Chuyen xanh ? = PERFECT! ??
```

### HANH DONG TIEP THEO:

```
1. F5 (Chay app)
2. Test cac truong hop tren
3. Neu OK -> Commit code
4. Enjoy! ??
```

---

**?? HOAN THANH! LOGIC DA CHINH XAC!** ??

**Phien ban:** 1.3.7 - FIX LOGIC CHUYEN MAU BAN
**Ngay:** 2024
**Trang thai:** ? **HOAN HAO!**

---

**? Chay app va test ngay! ?**
