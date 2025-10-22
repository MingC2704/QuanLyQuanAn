# QUICK START - HUONG DAN NHANH

## Buoc 1: Tao Database

### Cach 1: Dung PowerShell (DE NHAT - TU DONG)
```powershell
# Click phai vao file Deploy-Database.ps1
# Chon "Run with PowerShell"

# Hoac mo PowerShell va chay:
.\Deploy-Database.ps1
```

Script se tu dong:
- Kiem tra SQL Server nao dang chay
- Tao database QuanLyQuanAn
- Hoi co muon tu dong cap nhat App.config khong

### Cach 2: Dung BAT file
```cmd
# Click doi vao file Create-Database.bat
Create-Database.bat
```

### Cach 3: Su dung SSMS (Thu cong)
1. Mo SQL Server Management Studio
2. Ket noi den server
3. Mo file `Database_QuanLyQuanAn.sql`
4. Nhan F5 de chay

## Buoc 2: Kiem tra Connection String

Mo file: `QuanLyQuanAn.GUI\App.config`

Chon connection string phu hop:

### LocalDB (Mac dinh):
```xml
<add name="QuanLyQuanAnDB" 
     connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
     providerName="System.Data.SqlClient" />
```

### SQL Server:
```xml
<add name="QuanLyQuanAnDB" 
     connectionString="Data Source=.;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
     providerName="System.Data.SqlClient" />
```

### SQL Server Express:
```xml
<add name="QuanLyQuanAnDB" 
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
     providerName="System.Data.SqlClient" />
```

## Buoc 3: Chay ung dung

1. Mo Visual Studio
2. Nhan F5 hoac click Start
3. Dang nhap voi:
   - **Tai khoan**: admin
   - **Mat khau**: admin

## Dang ky tai khoan moi

1. Click link "Dang ki tai day!"
2. Dien thong tin:
   - Tai khoan (bat buoc, toi thieu 3 ky tu)
   - Mat khau (bat buoc, toi thieu 6 ky tu)
   - Xac nhan mat khau
   - Ho ten, Email, SDT (tuy chon)
3. Click "Dang Ky"

## Xu ly loi

### Loi: "Cannot open database 'QuanLyQuanAn'"

**Giai phap**:
1. Chay lai script tao database
2. Kiem tra SQL Server dang chay
3. Xem file `KHAC_PHUC_LOI_DATABASE.md`

### Loi: "Login failed"

**Giai phap**:
1. Kiem tra connection string
2. Kiem tra Windows Authentication duoc bat
3. Chay Visual Studio voi quyen Administrator

### Loi: "Could not load file or assembly"

**Giai phap**:
1. Rebuild solution (Ctrl + Shift + B)
2. Clean solution roi Build lai
3. Kiem tra .NET Framework 4.7.2 da cai dat

## Tai khoan mac dinh

| Vai tro | Tai khoan | Mat khau |
|---------|-----------|----------|
| Admin | admin | admin |
| Quan Ly | quanly | quanly123 |
| Nhan Vien | nhanvien1 | nhanvien123 |

## Cac chuc nang chinh

### 1. Ban Hang
- Chon ban
- Chon mon an theo danh muc
- Them vao hoa don
- Thanh toan

### 2. Quan Ly Mon An
- Them/Sua/Xoa mon an
- Phan loai theo danh muc
- Tim kiem mon

### 3. Quan Ly Ban
- Them/Sua/Xoa ban
- Quan ly trang thai ban
- Sap xep theo vi tri

### 4. Quan Ly User
- Dang ky tai khoan moi
- Dang nhap
- Phan quyen theo vai tro

## Lien he

- GitHub: https://github.com/MingC2704/QuanLyQuanAn
- Issues: https://github.com/MingC2704/QuanLyQuanAn/issues

---

**Phien ban**: 1.1  
**Cap nhat**: 2024
