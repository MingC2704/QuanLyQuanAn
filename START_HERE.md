# ?? START HERE - HUONG DAN BAT DAU

## ? TRANG THAI HIEN TAI

### DA HOAN THANH:
- ? Database QuanLyQuanAn da duoc tao
- ? Du lieu mau da duoc insert
- ? Encoding da duoc fix
- ? Files Models/DAO da duoc restore tu Git
- ? Bin/Obj da duoc xoa de force rebuild

### SERVER THONG TIN:
```
Server: LAPTOP-9LR265B7\SQLEXPRESS01
Database: QuanLyQuanAn
User: admin / admin
```

---

## ?? BAT DAU NGAY - CHI 3 BUOC!

### BUOC 1: Mo Visual Studio

```
1. Double-click file: QuanLyQuanAn.sln
2. Hoac mo tu Visual Studio > Open Project
```

### BUOC 2: Rebuild Solution

```
Nhan: Ctrl + Shift + B

Hoac: Menu > Build > Rebuild Solution
```

**Ket qua mong doi:**
```
========== Rebuild All: 3 succeeded, 0 failed ==========
```

### BUOC 3: Chay ung dung

```
Nhan: F5

Hoac: Menu > Debug > Start Debugging
```

**Ket qua:**
- Form Login hien thi
- Login: `admin` / `admin`
- FormMain hien thi
- THANH CONG! ??

---

## ?? TEST NHANH

Sau khi login, test:

1. **Menu "Ban Hang":**
   - Chon ban -> KHONG bi loi
   - Order mon -> Thanh cong
   - Thanh toan -> OK

2. **Menu "Chuc Nang" > "Quan Ly Ban":**
   - Them ban moi -> OK
   - Sua ban -> OK

3. **Menu "Chuc Nang" > "Quan Ly Mon An":**
   - Them mon -> OK
   - Upload hinh anh -> OK

---

## ? NEU BI LOI

### Loi 1: Build failed (Models/DAO not found)

**Giai phap:**
```
1. Close Visual Studio
2. Xoa folder bin/ va obj/ trong tat ca projects
3. Mo lai Visual Studio
4. Rebuild
```

### Loi 2: Chon ban bi loi (CHECK constraint)

**Giai phap:**
```cmd
Fix-QuestionMark-Final.bat
```

### Loi 3: Khac

**Xem tai lieu:**
- `XU_LY_LOI.md` - Xu ly loi tong quat
- `XU_LY_LOI_CHON_BAN.md` - Loi chon ban
- `FIX_DAU_CHAM_HOI_TRIET_DE.md` - Fix loi dau ?

---

## ?? TAI LIEU THAM KHAO

### Bat dau:
- ? `START_HERE.md` (File nay)
- `QUICK_START.md` - Huong dan nhanh
- `HOAN_THANH_SETUP.md` - Tong ket setup

### Database:
- `Database_QuanLyQuanAn.sql` - Script SQL
- `Recreate-Database-Fresh.bat` - Tao lai database
- `Fix-QuestionMark-Final.bat` - Fix encoding

### Xu ly loi:
- `XU_LY_LOI.md`
- `XU_LY_LOI_CHON_BAN.md`
- `FIX_DAU_CHAM_HOI_TRIET_DE.md`

### Chi tiet:
- `TONG_KET_DATABASE_VA_PROJECT.md`
- `DA_RESTORE_CAN_RELOAD.md`

---

## ?? CHUYEN MON

### Kiem tra Git:

```cmd
cd C:\Users\HP\Source\Repos\QuanLyQuanAn
git status
```

### Commit thay doi (Tuy chon):

```cmd
git add .
git commit -m "Setup complete"
git push origin master
```

### Xem database trong SSMS:

```sql
USE QuanLyQuanAn;

-- Xem so ban
SELECT COUNT(*) FROM Ban;

-- Xem so mon an
SELECT COUNT(*) FROM MonAn;

-- Xem users
SELECT * FROM Users;
```

---

## ? TOM TAT

```
1. Mo Visual Studio: QuanLyQuanAn.sln
2. Rebuild: Ctrl + Shift + B
3. Run: F5
4. Login: admin / admin
```

**4 BUOC LA XONG!**

---

## ?? GOI Y

### Lan dau chay:
- Test tat ca chuc nang
- Kiem tra ban hang
- Thu thanh toan

### Phat trien:
- Xem code trong cac file BUS
- Hieu cach hoat dong cua DAO
- Custom theo y muon

### Debug:
- Dat breakpoint trong code
- F10/F11 de step qua code
- Xem gia tri bien

---

## ?? HO TRO

### Van de:
1. Xem file tai lieu tuong ung
2. Tao issue tren GitHub
3. Hoac lien he nguoi phat trien

### GitHub:
https://github.com/MingC2704/QuanLyQuanAn

---

**READY TO RUN!** ??

Chi can mo Visual Studio va nhan F5!

**CHUC THANH CONG!** ?
