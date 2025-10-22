# FIX TRIET DE LOI DAU ? TRONG DATABASE

## VAN DE

Khi chon ban, bi loi:
```
The INSERT statement conflicted with the CHECK constraint 'CHK_HoaDon_TrangThai'
```

**Nguyen nhan:** 
- Database luu gia tri co dau `?` thay vi tieng Viet
- Vi du: `'Ch?a thanh toán'` -> `'Ch?a thanh to?n'`
- Constraint check khong khop

## GIAI PHAP TRIET DE

### BUOC 1: Chay script fix manh

```cmd
Fix-QuestionMark-Final.bat
```

Script nay **MANH HON** cac script truoc:
- ? Xoa TAT CA constraints cu
- ? Sua TAT CA du lieu co dau `?`
- ? Sua ca du lieu NULL hoac rong
- ? Tao lai constraints dung
- ? Test insert de dam bao OK
- ? Kiem tra khong con dau `?`
- ? Luu log chi tiet

### BUOC 2: Kiem tra ket qua

File `fix-result.log` se chua:
```
[1] Xoa tat ca constraints cu...
  - Da xoa cac constraints cu

[2] Sua du lieu co dau ?...
  - Dang sua HoaDon...
    OK
  - Dang sua Ban...
    OK
  - Dang sua MonAn...
    OK
  - Dang sua Users...
    OK

[3] Tao lai constraints...
  - Da tao CHK_HoaDon_TrangThai
  - Da tao CHK_Ban_TrangThai
  - Da tao CHK_MonAn_TrangThai
  - Da tao CHK_Users_VaiTro

[4] Kiem tra du lieu sau khi sua...
HoaDon.TrangThai:
Ch?a thanh toán    2
?ã thanh toán      5

Ban.TrangThai:
Tr?ng              12

...

[5] Test insert du lieu moi...
  [OK] Test insert HoaDon thanh cong!
  [OK] Test hoan tat!

[6] Kiem tra dau ? con lai...
  [OK] Khong con dau ? nao!

HOAN THANH!
```

### BUOC 3: Rebuild va test

```cmd
# Trong Visual Studio:
1. Clean Solution
2. Rebuild Solution (Ctrl + Shift + B)
3. Chay ung dung (F5)
4. Chon ban
5. Order mon
```

## TAI SAO SCRIPT NAY MANH HON?

### Script cu (Fix-Database-Encoding.bat):
```sql
-- Chi update du lieu khop
UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' 
WHERE TrangThai = 'Ch?a thanh toán';
```
**Van de:** Du lieu da bi loi thanh `'Ch?a thanh to?n'` nen WHERE khong khop!

### Script moi (Fix-QuestionMark-Final.bat):
```sql
-- Update TAT CA du lieu khong hop le
UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' 
WHERE TrangThai LIKE '%?%' 
   OR TrangThai NOT IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y');
```
**Uu diem:** Bat tat ca du lieu sai va sua het!

## CHI TIET SCRIPT

### 1. Xoa constraints cu
```sql
-- Dynamic SQL de xoa tat ca
DECLARE @SQL NVARCHAR(MAX) = '';
SELECT @SQL = @SQL + 'ALTER TABLE ... DROP CONSTRAINT ...'
FROM sys.check_constraints
WHERE name LIKE 'CHK_%';
EXEC sp_executesql @SQL;
```

### 2. Sua du lieu
```sql
-- HoaDon: Sua tat ca khong hop le
UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' 
WHERE TrangThai LIKE '%?%' 
   OR TrangThai NOT IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y');

-- Sua ca NULL
UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán' 
WHERE TrangThai IS NULL OR LTRIM(RTRIM(TrangThai)) = '';
```

### 3. Tao lai constraints
```sql
-- Check ton tai truoc khi tao
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = 'CHK_HoaDon_TrangThai')
BEGIN
    ALTER TABLE HoaDon 
    ADD CONSTRAINT CHK_HoaDon_TrangThai 
    CHECK (TrangThai IN (N'Ch?a thanh toán', N'?ã thanh toán', N'?ã h?y'));
END
```

### 4. Test insert
```sql
BEGIN TRY
    BEGIN TRANSACTION;
    
    INSERT INTO HoaDon (...) VALUES (...);
    PRINT N'[OK] Test thanh cong!';
    
    DELETE FROM HoaDon WHERE MaHoaDon = SCOPE_IDENTITY();
    COMMIT;
END TRY
BEGIN CATCH
    ROLLBACK;
    PRINT N'[ERROR] ' + ERROR_MESSAGE();
END CATCH
```

### 5. Verify
```sql
-- Kiem tra con dau ? khong
IF EXISTS (SELECT 1 FROM HoaDon WHERE TrangThai LIKE '%?%')
BEGIN
    PRINT N'[!] Van con dau ?';
END
ELSE
BEGIN
    PRINT N'[OK] Khong con dau ? nao!';
END
```

## XU LY LOI

### Loi 1: "sqlcmd is not recognized"

**Giai phap:**
```cmd
# Cai dat SQL Server Command Line Tools
https://aka.ms/odbc171
```

### Loi 2: "Login failed"

**Giai phap:**
```cmd
# Chay cmd AS ADMINISTRATOR
Click phai cmd.exe > Run as administrator
```

### Loi 3: "Cannot open database"

**Giai phap:**
```cmd
# Tao lai database
Create-Database-MyServer.bat
```

### Loi 4: Van bi loi sau khi chay script

**Kiem tra log:**
```cmd
# Mo file fix-result.log
notepad fix-result.log

# Tim dong co [ERROR] hoac [!]
```

**Neu thay loi, chay lai:**
```cmd
Fix-QuestionMark-Final.bat
```

## KIEM TRA BANG TAY

### Trong SSMS:

```sql
USE QuanLyQuanAn;
GO

-- 1. Xem du lieu HoaDon
SELECT TrangThai, COUNT(*) 
FROM HoaDon 
GROUP BY TrangThai;

-- KET QUA PHAI LA:
-- Ch?a thanh toán    X
-- ?ã thanh toán      Y
-- ?ã h?y             Z
-- (KHONG duoc co dau ?)

-- 2. Xem constraints
SELECT name, definition 
FROM sys.check_constraints 
WHERE name LIKE 'CHK_%';

-- KET QUA PHAI CO:
-- CHK_HoaDon_TrangThai    ([TrangThai]=N'Ch?a thanh toán'...)
-- CHK_Ban_TrangThai       ([TrangThai]=N'Tr?ng'...)
-- ...

-- 3. Test insert
BEGIN TRANSACTION;

INSERT INTO HoaDon (MaBan, NgayTao, TongTien, GiamGia, ThanhTien, TrangThai)
VALUES (1, GETDATE(), 0, 0, 0, N'Ch?a thanh toán');
-- PHAI THANH CONG!

ROLLBACK; -- Khong luu
GO
```

## SO SANH CAC SCRIPT

| Script | Manh do | Tinh nang | Ket qua |
|--------|---------|-----------|---------|
| Fix-Database-Encoding.bat | ?? | Basic update | Khong sua het |
| Reset-Ban-Status.bat | ??? | Reset ban | Chi reset ban |
| **Fix-QuestionMark-Final.bat** | ????? | **Full fix** | **Sua triet de** |

## CHECKLIST

### Truoc khi chay:
- [ ] SQL Server dang chay
- [ ] Co file Fix-QuestionMark-Final.sql
- [ ] Co file Fix-QuestionMark-Final.bat
- [ ] Connection string dung

### Sau khi chay:
- [ ] Khong co [ERROR] trong log
- [ ] Thay "[OK] Khong con dau ? nao!"
- [ ] Test insert thanh cong
- [ ] Rebuild solution OK
- [ ] Chay ung dung OK
- [ ] Chon ban thanh cong
- [ ] Order mon thanh cong

## LINK LIEN QUAN

1. **FIX_LOI_CONSTRAINT.md** - Giai thich loi constraint
2. **FIX_LOI_CHON_BAN.md** - Loi khi chon ban
3. **KHAC_PHUC_LOI_DATABASE.md** - Cac loi khac

## FILES DA TAO

1. ? `Fix-QuestionMark-Final.sql` - Script SQL manh
2. ? `Fix-QuestionMark-Final.bat` - Script tu dong
3. ? `FIX_DAU_CHAM_HOI_TRIET_DE.md` - Huong dan nay

## TOM TAT

### Chi can 3 buoc:

```cmd
# 1. Chay script
Fix-QuestionMark-Final.bat

# 2. Rebuild
Ctrl + Shift + B

# 3. Chay app
F5
```

### Neu van loi:
```cmd
# Xem log
notepad fix-result.log

# Chay lai
Fix-QuestionMark-Final.bat
```

---

**Phien ban**: 1.3.0 - FIX TRIET DE
**Ngay**: 2024
**Trang thai**: MANH NHAT ?

**Luu y:** Day la script manh nhat, sua TRIET DE loi dau `?`!
