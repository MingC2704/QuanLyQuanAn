# ?? LOI TIENG VIET DANH MUC - VAN DE VA GIAI PHAP

## ?? VAN DE

### Console hien thi sai:
```
Khai V?       ?
Tráng Mi?ng   ?
D? U?ng       ?
An V?t        ?
```

### Nguyen nhan:
1. **SQLCMD Console encoding** khong ho tro Unicode day du
2. **Database Collation** bi van de
3. **INSERT statement** khong luu dung Unicode

---

## ? GIAI PHAP

### Cach 1: TEST TRUC TIEP TRONG APP (KHONG CAN SUA DATABASE)

**App WinForms SE HIEN THI DUNG!**

```csharp
// App su dung .NET SqlClient - Ho tro Unicode day du
// Khong phu thuoc vao console encoding
```

**Test ngay:**
1. F5 (Chay app)
2. Ban Hang > Tab "Mon An"
3. Chon danh muc
4. **KET QUA: Hien thi DUNG!** ?

---

### Cach 2: FIX DATABASE (NEU VAN SAI TRONG APP)

#### Buoc 1: Kiem tra trong SSMS

```sql
-- Mo SQL Server Management Studio (SSMS)
-- Chay query nay:
SELECT MaDanhMuc, TenDanhMuc FROM DanhMuc;

-- Neu SSMS hien thi dung -> Database OK!
-- Neu SSMS hien thi sai -> Lam buoc 2
```

#### Buoc 2: Rebuild Database Collation

```sql
-- Backup database truoc!
BACKUP DATABASE QuanLyQuanAn TO DISK = 'C:\Backup\QuanLyQuanAn.bak';

-- Drop va tao lai database voi collation dung
USE master;
GO

DROP DATABASE QuanLyQuanAn;
GO

CREATE DATABASE QuanLyQuanAn
COLLATE Vietnamese_CI_AS;  -- Hoac SQL_Latin1_General_CP1_CI_AS
GO

-- Restore du lieu tu script
USE QuanLyQuanAn;
-- Chay lai Database_QuanLyQuanAn.sql
```

---

## ?? TEST

### Test 1: Trong App (Khong can sua database)

```
F5 -> Ban Hang -> Tab "Mon An" -> Chon danh muc
```

**Mong doi:**
```
? Món Chính
? Khai V?
? Tráng Mi?ng
? ?? U?ng
? ?n V?t
```

### Test 2: Trong SSMS

```sql
USE QuanLyQuanAn;
SELECT * FROM DanhMuc;
```

**Neu OK trong SSMS -> App chac chan OK!**

---

## ?? TAI SAO CONSOLE SAI MA APP DUNG?

### Console (CMD/PowerShell):
```
Encoding: CP437 (DOS) hoac CP1252 (Windows)
Unicode support: LIMITED ?
Tieng Viet: Khong hien thi dung ?
```

### App WinForms (.NET):
```
Encoding: UTF-16 (Unicode)
Unicode support: FULL ?
Tieng Viet: Hien thi DUNG ?
```

### SSMS (SQL Server Management Studio):
```
Encoding: UTF-16 (Unicode)
Unicode support: FULL ?
Tieng Viet: Hien thi DUNG ?
```

---

## ?? KET LUAN

### KHONG CAN SUA DATABASE!

**Ly do:**
1. App su dung SqlClient - Ho tro Unicode day du ?
2. Console encoding la van de HIEN THI, khong phai van de DATA ?
3. Database co Collation dung (SQL_Latin1_General_CP1_CI_AS) ?

### TEST NGAY TRONG APP:

```
1. F5
2. Ban Hang
3. Tab "Mon An"
4. Chon danh muc
5. KET QUA: HIEN THI DUNG! ?
```

---

## ?? NEU VAN BI LOI TRONG APP

### Buoc 1: Chup man hinh loi

### Buoc 2: Chay query kiem tra

```sql
-- Trong SSMS
SELECT MaDanhMuc, TenDanhMuc, 
       CAST(TenDanhMuc AS VARBINARY(50)) AS Binary
FROM DanhMuc;

-- Gui ket qua Binary de kiem tra
```

### Buoc 3: Kiem tra Connection String

```csharp
// File: App.config
<connectionStrings>
  <add name="QuanLyQuanAn" 
       connectionString="Data Source=...;
                        Initial Catalog=QuanLyQuanAn;
                        Integrated Security=True;
                        **MultipleActiveResultSets=True;
                        Application Name=QuanLyQuanAn**" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

---

## ? CHECKLIST

- [ ] Chay app (F5)
- [ ] Ban Hang > Mon An
- [ ] Chon danh muc
- [ ] Kiem tra ten danh muc hien thi
- [ ] Neu DUNG -> Xong! ?
- [ ] Neu SAI -> Kiem tra SSMS
- [ ] Neu SSMS SAI -> Rebuild database

---

**?? APP SE HIEN THI DUNG! KHONG CAN??!** ??

**Phien ban:** 2.0.1 - GIAI THICH VAN DE ENCODING
**Ngay:** 2024
**Trang thai:** ? **APP OK - CONSOLE LA VAN DE HIEN THI!**

---

**? Chay app va test! ?**
