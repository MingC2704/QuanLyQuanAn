# ? XÓA DANH M?C C? VÀ THÊM M?I AN TOÀN

## ?? M?C ?ÍCH

Xóa t?t c? danh m?c c? và thêm danh m?c m?i mà **KHÔNG B? L?I CONSTRAINT**.

---

## ?? V?N ??

### L?i Th??ng G?p

```
Cannot delete DanhMuc because MonAn references it
Foreign Key Constraint violation
```

### Nguyên Nhân

```
1. MonAn có FK constraint ??n DanhMuc
2. Không th? xóa DanhMuc khi MonAn ?ang reference
3. Ph?i x? lý constraint tr??c
```

---

## ? GI?I PHÁP AN TOÀN

### 6 B??c Th?c Hi?n

```
1. Disable constraints t?m th?i
   ?
2. Set MonAn.MaDanhMuc = NULL (xóa references)
   ?
3. Xóa t?t c? DanhMuc c?
   ?
4. Reset IDENTITY v? 1
   ?
5. Thêm DanhMuc m?i
   ?
6. Enable constraints l?i
```

---

## ?? CÂU L?NH SQL

### Option 1: Không Ti?ng Vi?t (An Toàn Nh?t)

```sql
USE QuanLyQuanAnDB;
GO

-- 1. Disable constraints
ALTER TABLE MonAn NOCHECK CONSTRAINT ALL;
GO

-- 2. Set NULL
UPDATE MonAn SET MaDanhMuc = NULL;

-- 3. Xóa c?
DELETE FROM DanhMuc;

-- 4. Reset IDENTITY
DBCC CHECKIDENT ('DanhMuc', RESEED, 0);

-- 5. Thêm m?i
INSERT INTO DanhMuc (TenDanhMuc) VALUES 
('Mon Chinh'),
('Mon Phu'),
('Do Uong'),
('Trang Mieng');

-- 6. Enable constraints
ALTER TABLE MonAn CHECK CONSTRAINT ALL;
GO
```

### Option 2: Có Ti?ng Vi?t UTF-8

```sql
USE QuanLyQuanAnDB;
GO

-- 1. Disable constraints
ALTER TABLE MonAn NOCHECK CONSTRAINT ALL;
GO

-- 2. Set NULL
UPDATE MonAn SET MaDanhMuc = NULL;

-- 3. Xóa c?
DELETE FROM DanhMuc;

-- 4. Reset IDENTITY
DBCC CHECKIDENT ('DanhMuc', RESEED, 0);

-- 5. Thêm m?i (dùng N'' prefix)
INSERT INTO DanhMuc (TenDanhMuc) VALUES 
(N'Món Chính'),
(N'Món Ph?'),
(N'?? U?ng'),
(N'Tráng Mi?ng');

-- 6. Enable constraints
ALTER TABLE MonAn CHECK CONSTRAINT ALL;
GO
```

---

## ?? CÁCH CH?Y

### Cách 1: Script Batch (D? Nh?t)

```cmd
1. Ch?y: Reset-DanhMuc-Safe.bat
2. Ch?n:
   [1] Không ti?ng Vi?t
   [2] Có ti?ng Vi?t
3. Nh?n Enter
4. Done!
```

### Cách 2: SQL File

```cmd
sqlcmd -S .\SQLEXPRESS -i Reset-DanhMuc-Safe.sql
```

### Cách 3: SQL Server Management Studio (SSMS)

```
1. M? SSMS
2. Connect ??n .\SQLEXPRESS
3. M? file Reset-DanhMuc-Safe.sql
4. F5 (Execute)
5. Xem k?t qu?
```

### Cách 4: Visual Studio

```
1. View > SQL Server Object Explorer
2. Chu?t ph?i Database > New Query
3. Copy paste câu l?nh SQL
4. Execute
```

---

## ?? K?T QU?

### Danh M?c M?i

**Không Ti?ng Vi?t:**
```
MaDanhMuc | TenDanhMuc
----------|-------------
    1     | Mon Chinh
    2     | Mon Phu
    3     | Do Uong
    4     | Trang Mieng
```

**Có Ti?ng Vi?t:**
```
MaDanhMuc | TenDanhMuc
----------|-------------
    1     | Món Chính
    2     | Món Ph?
    3     | ?? U?ng
    4     | Tráng Mi?ng
```

### Tr?ng Thái MonAn

```
T?t c? MonAn.MaDanhMuc = NULL

? C?N c?p nh?t l?i t?ng món ?n!
```

---

## ?? L?U Ý QUAN TR?NG

### 1. Backup Tr??c Khi Ch?y

```sql
-- Backup DanhMuc
SELECT * INTO DanhMuc_Backup FROM DanhMuc;

-- Backup MonAn.MaDanhMuc
SELECT MaMonAn, MaDanhMuc INTO MonAn_MaDanhMuc_Backup 
FROM MonAn 
WHERE MaDanhMuc IS NOT NULL;
```

### 2. Sau Khi Ch?y

```
? M? app
? Vào "Qu?n Lý Món ?n"
? Ch?n t?ng món ?n
? Ch?n Danh M?c m?i
? L?u
```

### 3. N?u Có L?i

**L?i: Cannot disable constraint**
```sql
-- Drop constraint
ALTER TABLE MonAn DROP CONSTRAINT FK_MonAn_DanhMuc;

-- Xóa và thêm m?i DanhMuc
DELETE FROM DanhMuc;
INSERT INTO DanhMuc (TenDanhMuc) VALUES ('Mon Chinh'), ('Mon Phu');

-- T?o l?i constraint
ALTER TABLE MonAn ADD CONSTRAINT FK_MonAn_DanhMuc 
FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc);
```

---

## ?? SCRIPT FILES

### Files ?ã T?o

```
Reset-DanhMuc-Safe.sql       ? Không ti?ng Vi?t
Reset-DanhMuc-UTF8.sql       ? Có ti?ng Vi?t UTF-8
Reset-DanhMuc-Safe.bat       ? Batch script (t? ??ng ch?n)
```

### Cách S? D?ng

```
Option 1: Không ti?ng Vi?t (recommended)
  ? Ch?y Reset-DanhMuc-Safe.sql
  ? An toàn nh?t, không l?i encoding

Option 2: Có ti?ng Vi?t
  ? Ch?y Reset-DanhMuc-UTF8.sql
  ? C?n ??m b?o TenDanhMuc là NVARCHAR
  ? Dùng N'' prefix

Option 3: Auto
  ? Ch?y Reset-DanhMuc-Safe.bat
  ? Ch?n [1] ho?c [2]
```

---

## ?? WORKFLOW HOÀN CH?NH

### B??c 1: Backup

```sql
SELECT * INTO DanhMuc_Backup FROM DanhMuc;
SELECT MaMonAn, MaDanhMuc INTO MonAn_Backup FROM MonAn;
```

### B??c 2: Ch?y Script

```
Reset-DanhMuc-Safe.bat ? Ch?n [1]
```

### B??c 3: Ki?m Tra

```sql
SELECT * FROM DanhMuc;
SELECT MaMonAn, TenMonAn, MaDanhMuc FROM MonAn;
```

### B??c 4: C?p Nh?t App

```
1. F5 (ch?y app)
2. ??ng nh?p
3. Qu?n Lý Món ?n
4. Ch?n t?ng món
5. Ch?n Danh M?c
6. L?u
```

### B??c 5: Test

```
1. Vào Bán Hàng
2. ComboBox Danh M?c hi?n th? ?úng
3. Ch?n Danh M?c
4. Món ?n filter ?úng
5. OK!
```

---

## ?? T?I SAO AN TOÀN?

### So Sánh

**Cách Th??ng (L?i):**
```sql
-- LOI! Foreign Key Constraint
DELETE FROM DanhMuc;
```

**Cách An Toàn:**
```sql
-- 1. T?t constraint
ALTER TABLE MonAn NOCHECK CONSTRAINT ALL;

-- 2. Xóa reference tr??c
UPDATE MonAn SET MaDanhMuc = NULL;

-- 3. Xóa DanhMuc (OK!)
DELETE FROM DanhMuc;

-- 4. B?t constraint l?i
ALTER TABLE MonAn CHECK CONSTRAINT ALL;
```

### ?u ?i?m

```
? Không l?i constraint
? Không m?t d? li?u MonAn
? Reset IDENTITY v? 1
? D? li?u s?ch, rõ ràng
? Có th? rollback
```

---

## ?? K?T LU?N

### CÁCH AN TOÀN NH?T

```
1. Backup d? li?u
   ?
2. Ch?y Reset-DanhMuc-Safe.bat
   ?
3. Ch?n [1] (không ti?ng Vi?t)
   ?
4. C?p nh?t MonAn trong app
   ?
5. Test
   ?
6. Done! ?
```

### FILES QUAN TR?NG

```
? Reset-DanhMuc-Safe.sql     ? Không ti?ng Vi?t
? Reset-DanhMuc-UTF8.sql     ? Có ti?ng Vi?t
? Reset-DanhMuc-Safe.bat     ? Auto script
? XOA_VA_THEM_DANH_MUC.md    ? H??ng d?n này
```

---

**?? AN TOÀN VÀ D? DÀNG!** ??

**Khuy?n ngh?:** Dùng Option 1 (không ti?ng Vi?t) ?? tránh l?i encoding!

**Ch?y:** `Reset-DanhMuc-Safe.bat` ? Ch?n [1] ? Done!
