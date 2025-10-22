# KHAC PHUC LOI - CHON BAN BI LOI

## LOI BAN DANG GAP

```
The INSERT statement conflicted with the CHECK constraint 'CHK_HoaDon_TrangThai'
```

**Hien tuong:**
- Click chon ban -> Bi loi
- Khong the tao hoa don moi
- Hien thi thong bao loi constraint

---

## GIAI PHAP

### CACH 1: SCRIPT MANH NHAT (KHUY?N NGH?) ?????

```cmd
Fix-QuestionMark-Final.bat
```

**Uu diem:**
- ? Sua TRIET DE tat ca loi dau `?`
- ? Tu dong kiem tra va sua
- ? Luu log chi tiet
- ? Test insert de dam bao OK
- ? Khong can chay nhieu lan

**Chi tiet:** [FIX_DAU_CHAM_HOI_TRIET_DE.md](FIX_DAU_CHAM_HOI_TRIET_DE.md)

---

### CACH 2: Script cu (Khong khuyen nghi)

```cmd
Fix-Database-Encoding.bat
```

**Van de:**
- ? Khong sua het du lieu co dau `?`
- ? Can chay nhieu lan
- ? Khong co verify

---

## SAU KHI CHAY SCRIPT

```cmd
# 1. Kiem tra ket qua
notepad fix-result.log

# 2. Rebuild solution
Ctrl + Shift + B

# 3. Chay ung dung
F5

# 4. Test
- Click chon ban
- Order mon
- Thanh toan
```

---

## KIEM TRA THANH CONG

### Trong fix-result.log, phai thay:

```
[OK] Test insert HoaDon thanh cong!
[OK] Khong con dau ? nao!
HOAN THANH!
```

### Trong ung dung:

1. **Chon ban:**
   - Click ban -> KHONG bi loi
   - Hien thi "[Ban XX]" ben canh CHI TIET HOA DON

2. **Order mon:**
   - Chon danh muc -> Hien thi popup
   - Chon mon -> Nhap so luong
   - Du lieu hien thi trong grid

3. **Thanh toan:**
   - Nhap giam gia
   - Click "Thanh toan"
   - Hien thi popup xac nhan
   - Thanh cong!

---

## NEU VAN BI LOI

### Loi 1: sqlcmd khong ton tai

**Giai phap:**
Cai dat SQL Server Command Line Tools:
https://aka.ms/odbc171

### Loi 2: Login failed

**Giai phap:**
```cmd
# Chay cmd AS ADMINISTRATOR
Click phai > Run as administrator
```

### Loi 3: Van bi loi sau khi chay script

**Kiem tra:**
```cmd
# 1. Xem log
notepad fix-result.log

# 2. Kiem tra SQL Server dang chay
sc query MSSQL$SQLEXPRESS01

# 3. Chay lai script
Fix-QuestionMark-Final.bat

# 4. Neu van loi, tao lai database
Create-Database-MyServer.bat
```

---

## CAC SCRIPT KHAC

| Script | Muc dich | Khi nao dung |
|--------|----------|--------------|
| **Fix-QuestionMark-Final.bat** | **Fix loi dau ?** | **LOI CHON BAN** ? |
| Reset-Ban-Status.bat | Reset trang thai ban | Tat ca ban mau do |
| Create-Database-MyServer.bat | Tao lai database | Database bi hong |
| Fix-Database-Encoding.bat | Fix encoding (cu) | Khong nen dung |

---

## QUY TRINH XU LY DAY DU

```mermaid
graph TD
    A[Loi chon ban] --> B[Chay Fix-QuestionMark-Final.bat]
    B --> C{Thanh cong?}
    C -->|Co| D[Rebuild solution]
    C -->|Khong| E[Xem fix-result.log]
    E --> F[Chay lai script]
    D --> G[Chay app va test]
    G --> H{OK?}
    H -->|Co| I[XONG!]
    H -->|Khong| J[Tao lai database]
```

---

## TAI LIEU LIEN QUAN

1. **FIX_DAU_CHAM_HOI_TRIET_DE.md** - Huong dan chi tiet
2. **FIX_QUESTION_MARK.md** - Huong dan nhanh
3. **FIX_LOI_CHON_BAN.md** - Loi chon ban va hien thi so ban
4. **FIX_LOI_CONSTRAINT.md** - Giai thich loi constraint
5. **HUONG_DAN_CHO_SERVER_CUA_BAN.md** - Cai dat database

---

## TOM TAT

### Loi: "CHECK constraint 'CHK_HoaDon_TrangThai'"

### Giai phap:
```cmd
Fix-QuestionMark-Final.bat
```

### Sau do:
```cmd
Rebuild > F5 > Test
```

### Neu van loi:
```cmd
notepad fix-result.log
```

---

**Phien ban**: 1.3.0
**Ngay**: 2024  
**Trang thai**: FIX TRIET DE ?

**GHI CHU:** Script Fix-QuestionMark-Final.bat la MANH NHAT, KHONG can chay cac script khac!
