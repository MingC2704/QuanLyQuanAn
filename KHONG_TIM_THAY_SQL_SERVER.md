# ?? LOI: KHONG TIM THAY SQL SERVER

## BAN DANG GAP VAN DE GI?

Khi chay `Setup-Database-Simple.bat`, ban thay:
```
Trying LocalDB...
Trying SQL Server Express...
Trying SQL Server...
FAILED! Could not create database
```

## NGUYEN NHAN

May tinh cua ban **CHUA CO SQL SERVER**.

## GIAI PHAP - 2 LUA CHON

### ?? LUA CHON 1: CAI DAT LOCALDB (KHUYEN NGHI - 5 PHUT)

**Tai sao chon LocalDB?**
- ? Nhe nhat (chi 50 MB)
- ? Cai dat nhanh nhat (5 phut)
- ? Du cho hoc tap va phat trien
- ? Khong can cau hinh gi them

**CAC BUOC CAI DAT:**

1. **Tai LocalDB:**
   - Link truc tiep: https://go.microsoft.com/fwlink/?linkid=866658
   - File: `SqlLocalDB.msi` (~50 MB)

2. **Cai dat:**
   - Double click file vua tai
   - Click "Next" > "I accept" > "Install"
   - Doi 2-3 phut
   - Click "Finish"

3. **Kiem tra:**
   ```cmd
   sqllocaldb info
   ```
   Neu thay "MSSQLLocalDB" => THANH CONG!

4. **Tao database:**
   ```cmd
   Setup-Database-Simple.bat
   ```

5. **Cap nhat App.config:**
   - Mo file: `QuanLyQuanAn.GUI\App.config`
   - Tim dong co: `<add name="QuanLyQuanAnDB"`
   - Dam bao connection string la:
   ```xml
   connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyQuanAn;Integrated Security=True"
   ```

6. **Chay ung dung:**
   - Visual Studio > F5
   - Dang nhap: admin / admin

**XONG! ?**

---

### ?? LUA CHON 2: CAI DAT SQL SERVER EXPRESS (15-30 PHUT)

**Tai sao chon SQL Server Express?**
- ? Day du tinh nang hon LocalDB
- ? Van mien phi
- ? Phu hop cho du an lon hon

**CAC BUOC CAI DAT:**

1. **Tai SQL Server Express:**
   - Link: https://www.microsoft.com/sql-server/sql-server-downloads
   - Keo xuong muc "Express"
   - Click "Download now"

2. **Cai dat (Chon BASIC):**
   - Chay file vua tai
   - Chon "Basic"
   - Dong y license
   - Chon thu muc (de mac dinh)
   - Click "Install"
   - Doi 10-15 phut
   - **LUU LAI "Server name"** (thuong la: `COMPUTERNAME\SQLEXPRESS`)
   - Click "Close"

3. **Khoi dong lai may** (quan trong!)

4. **Kiem tra:**
   ```cmd
   sc query MSSQL$SQLEXPRESS
   ```
   Neu thay "RUNNING" => THANH CONG!

5. **Tao database:**
   ```cmd
   Setup-Database-Simple.bat
   ```

6. **Cap nhat App.config:**
   - Connection string:
   ```xml
   connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanAn;Integrated Security=True"
   ```

7. **Chay ung dung:**
   - Visual Studio > F5
   - Dang nhap: admin / admin

**XONG! ?**

---

## ?? CAC LENH HUU ICH

### Kiem tra da co SQL Server chua?
```cmd
# Kiem tra LocalDB
sqllocaldb info

# Kiem tra SQL Server Express
sc query MSSQL$SQLEXPRESS

# Kiem tra SQL Server
sc query MSSQLSERVER

# Chan doan toan dien
Diagnose-SqlServer.bat
```

### Test ket noi
```cmd
# LocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "SELECT @@VERSION"

# SQL Server Express
sqlcmd -S ".\SQLEXPRESS" -E -Q "SELECT @@VERSION"

# SQL Server
sqlcmd -S "." -E -Q "SELECT @@VERSION"
```

---

## ?? BANG SO SANH

| Dac diem | LocalDB | SQL Server Express |
|----------|---------|-------------------|
| **Kich thuoc** | 50 MB | 300 MB |
| **Thoi gian cai** | 5 phut | 15-30 phut |
| **Kho do** | De nhat ????? | Trung binh ??? |
| **Phu hop** | Hoc tap, dev nho | Du an nho-vua |
| **Can khoi dong lai** | Khong | Co |
| **Cau hinh** | Khong can | Can co ban |

---

## ? CAU HOI THUONG GAP

### Q: Toi nen chon cai gi?
**A:** LocalDB - nhe, nhanh, de cai dat.

### Q: Toi da cai SQL Server roi ma van loi?
**A:** 
1. Khoi dong lai may
2. Chay lai `Setup-Database-Simple.bat`
3. Neu van loi, chay `Diagnose-SqlServer.bat`

### Q: Toi khong muon cai dat gi ca?
**A:** Khong duoc, phai co SQL Server de luu du lieu.

### Q: Toi da co MySQL, co dung duoc khong?
**A:** Khong, project nay can SQL Server.

### Q: LocalDB co gioi han gi khong?
**A:** Co, database toi da 10GB, nhung du cho du an nay.

---

## ?? VAN GAP LOI?

### Loi 1: "sqllocaldb is not recognized"
**Giai phap:** Cai dat lai LocalDB tu link tren.

### Loi 2: "Failed to start LocalDB"
```cmd
sqllocaldb delete MSSQLLocalDB
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

### Loi 3: "Login failed"
**Giai phap:** Chay cmd AS ADMINISTRATOR roi chay lai script.

---

## ?? HO TRO

Van con loi? Lien he:
- GitHub Issues: https://github.com/MingC2704/QuanLyQuanAn/issues
- Chi tiet day du: [HUONG_DAN_CAI_SQL_SERVER.md](HUONG_DAN_CAI_SQL_SERVER.md)

---

## ? CHECKLIST

- [ ] Da tai LocalDB hoac SQL Server Express
- [ ] Da cai dat thanh cong
- [ ] Da khoi dong lai may (neu cai Express)
- [ ] `sqllocaldb info` hoat dong (neu dung LocalDB)
- [ ] `Setup-Database-Simple.bat` chay thanh cong
- [ ] Da cap nhat App.config
- [ ] Ung dung chay duoc
- [ ] Dang nhap thanh cong voi admin/admin

---

**Thoi gian tong:** 10-15 phut cho LocalDB, 30-45 phut cho SQL Server Express

**Luu y:** Sau khi cai dat xong, khoi dong lai may de dam bao moi thu hoat dong tot!
