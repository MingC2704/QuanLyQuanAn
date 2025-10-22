# CAI DAT SQL SERVER - HUONG DAN CHI TIET

## ?? VAN DE: BAN CHUA CO SQL SERVER

Neu ban thay loi "FAILED! Could not create database", nghia la may tinh chua co SQL Server.

## ?? GIAI PHAP: CAI DAT SQL SERVER

### BUOC 1: CHON PHIEN BAN

Co 3 phien ban MIEN PHI de chon:

| Phien ban | Kich thuoc | Khuyen nghi cho |
|-----------|-----------|-----------------|
| **LocalDB** | ~50 MB | Hoc tap, phat trien nho |
| **Express** | ~300 MB | Du an nho, vua |
| **Developer** | ~2 GB | Phat trien chuyen nghiep |

**? KHUYEN NGHI: LocalDB** (nhe nhat, de cai dat)

### BUOC 2: TAI XUONG

#### Option 1: LocalDB (KHUYEN NGHI)

**Cach A - Tai truc tiep:**
1. Truy cap: https://go.microsoft.com/fwlink/?linkid=866658
2. File: `SqlLocalDB.msi` (~50 MB)
3. Chay file va lam theo huong dan

**Cach B - Qua SQL Server Express:**
1. Truy cap: https://www.microsoft.com/sql-server/sql-server-downloads
2. Keo xuong muc "Express"
3. Click "Download now"
4. Chay file vua tai
5. Chon "Custom"
6. Trong Features, TICK CHon "LocalDB"
7. Click Next den het

#### Option 2: SQL Server Express

1. Truy cap: https://www.microsoft.com/sql-server/sql-server-downloads
2. Keo xuong muc "Express"
3. Click "Download now"
4. Chay file `SQL2022-SSEI-Expr.exe`
5. Chon loai cai dat:
   - **Basic**: Cai dat nhanh (khuyen nghi)
   - **Custom**: Tuy chinh cai dat
   - **Download Media**: Tai file ISO

#### Option 3: SQL Server Developer

1. Truy cap: https://www.microsoft.com/sql-server/sql-server-downloads
2. Keo xuong muc "Developer"
3. Click "Download now"
4. Lam tuong tu SQL Server Express

### BUOC 3: CAI DAT

#### Cai dat LocalDB:

1. **Chay SqlLocalDB.msi**
2. Click "Next"
3. Dong y License (Tick "I accept...")
4. Click "Install"
5. Doi 2-3 phut
6. Click "Finish"

**Kiem tra cai dat thanh cong:**
```cmd
sqllocaldb info
```

Neu thay "MSSQLLocalDB" thi thanh cong!

#### Cai dat SQL Server Express (Basic):

1. **Chay file setup**
2. Chon "Basic"
3. Dong y License
4. Chon thu muc cai dat (de mac dinh)
5. Click "Install"
6. Doi 10-15 phut
7. **Luu y**: Ghi lai Server Name hien ra
   - Thuong la: `COMPUTERNAME\SQLEXPRESS`
8. Click "Close"

#### Cai dat SQL Server Express (Custom):

1. **Chay file setup**
2. Chon "Custom"
3. Chon thu muc cai dat
4. Doi download Components
5. **Feature Selection**:
   - [x] Database Engine Services
   - [x] SQL Server Replication
   - [x] Client Tools Connectivity
   - [x] LocalDB (neu muon)
6. **Instance Configuration**:
   - Chon "Default instance" hoac "Named instance"
   - Ten mac dinh: SQLEXPRESS
7. **Server Configuration**:
   - De mac dinh hoac chon account
8. **Database Engine Configuration**:
   - Chon "Mixed Mode"
   - Dat mat khau cho SA account
   - Them user hien tai vao Administrators
9. Click "Install"
10. Doi 15-20 phut

### BUOC 4: KIEM TRA CAI DAT

#### Kiem tra LocalDB:
```cmd
sqllocaldb info
sqllocaldb start MSSQLLocalDB
sqllocaldb info MSSQLLocalDB
```

#### Kiem tra SQL Server Express:
```cmd
sc query MSSQL$SQLEXPRESS
```

Neu thay "STATE: 4 RUNNING" thi da chay.

#### Test ket noi:

**LocalDB:**
```cmd
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "SELECT @@VERSION"
```

**SQL Server Express:**
```cmd
sqlcmd -S ".\SQLEXPRESS" -E -Q "SELECT @@VERSION"
```

Neu thay thong tin phien ban SQL Server thi THANH CONG!

### BUOC 5: CAI DAT SQL SERVER MANAGEMENT STUDIO (SSMS) - TUY CHON

SSMS la cong cu quan ly SQL Server bang giao dien.

1. Tai: https://aka.ms/ssmsfullsetup
2. File: `SSMS-Setup-ENU.exe` (~600 MB)
3. Chay va cai dat
4. Khoi dong lai may
5. Mo SSMS
6. Ket noi:
   - **LocalDB**: `(localdb)\MSSQLLocalDB`
   - **Express**: `.\SQLEXPRESS`
   - Authentication: Windows Authentication

### BUOC 6: TAO DATABASE

Sau khi cai dat SQL Server, chay:

```cmd
# Chay script chan doan
Diagnose-SqlServer.bat

# Hoac tao database truc tiep
Setup-Database-Simple.bat
```

## ?? XU LY LOI

### Loi: "sqlcmd is not recognized"

**Nguyen nhan:** Chua cai SQL Server Command Line Tools

**Giai phap:**
1. Cai dat SQL Server (da bao gom sqlcmd)
2. Hoac tai rieng: https://aka.ms/odbc171

### Loi: "Failed to start LocalDB"

**Giai phap:**
```cmd
sqllocaldb delete MSSQLLocalDB
sqllocaldb create MSSQLLocalDB
sqllocaldb start MSSQLLocalDB
```

### Loi: "Network-related error"

**Nguyen nhan:** SQL Server chua chay

**Giai phap:**
1. Mo Services (Win + R > services.msc)
2. Tim "SQL Server (SQLEXPRESS)"
3. Click phai > Start

### Loi: "Login failed for user"

**Giai phap:**
1. Chay cmd/PowerShell AS ADMINISTRATOR
2. Hoac them user vao SQL Server Administrators

## ?? CHECKLIST SAU KHI CAI DAT

- [ ] SQL Server da duoc cai dat
- [ ] SQL Server Service dang chay
- [ ] sqlcmd da hoat dong
- [ ] Test ket noi thanh cong
- [ ] Da tao database QuanLyQuanAn
- [ ] Da cap nhat App.config
- [ ] Ung dung chay khong loi

## ?? THONG TIN THEM

### LocalDB vs Express vs Developer

| Tinh nang | LocalDB | Express | Developer |
|-----------|---------|---------|-----------|
| Kich thuoc | 50 MB | 300 MB | 2 GB |
| Gioi han RAM | - | 1 GB | Khong |
| Gioi han CPU | - | 4 cores | Khong |
| Gioi han DB size | 10 GB | 10 GB | Khong |
| Phu hop | Hoc tap | Small app | Phat trien |
| Chi phi | FREE | FREE | FREE |

### Connection Strings

**LocalDB:**
```
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyQuanAn;Integrated Security=True
```

**SQL Server Express:**
```
Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanAn;Integrated Security=True
```

**SQL Server (Default Instance):**
```
Data Source=.;Initial Catalog=QuanLyQuanAn;Integrated Security=True
```

## ?? HO TRO

Neu van con van de:

1. **Chay script chan doan:**
   ```
   Diagnose-SqlServer.bat
   ```

2. **Tao GitHub Issue:**
   - Dinh kem ket qua cua script chan doan
   - Mo ta chi tiet loi

3. **Lien he:**
   - GitHub: https://github.com/MingC2704/QuanLyQuanAn/issues

---

**Thoi gian cai dat uoc tinh:**
- LocalDB: 5 phut
- SQL Server Express (Basic): 15 phut
- SQL Server Express (Custom): 30 phut
- SQL Server Developer: 45 phut

**Luu y:** Can khoi dong lai may sau khi cai dat SQL Server!
