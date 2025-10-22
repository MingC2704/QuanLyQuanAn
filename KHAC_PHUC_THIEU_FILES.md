# KHAC PHUC LOI THIEU FILE MODELS VA DAO

## VAN DE

Build bi loi:
```
CS0234: The type or namespace name 'Models' does not exist
CS0234: The type or namespace name 'DAO' does not exist
```

## NGUYEN NHAN

Cac file trong folder Models/ va DAO/ chua duoc add vao project (.csproj)

## GIAI PHAP

### CACH 1: Tu dong add tat ca file (NHANH NHAT)

```cmd
# Trong Visual Studio:
1. Click phai vao project QuanLyQuanAn.DAL
2. Chon "Unload Project"
3. Click phai lai > "Edit QuanLyQuanAn.DAL.csproj"
4. Them doan code nay truoc tag </Project>:

<ItemGroup>
  <Compile Include="Models\**\*.cs" />
  <Compile Include="DAO\**\*.cs" />
</ItemGroup>

5. Save file
6. Click phai project > "Reload Project"
7. Rebuild Solution (Ctrl + Shift + B)
```

### CACH 2: Add tung file bang tay

```cmd
# Trong Solution Explorer:
1. Click phai vao project QuanLyQuanAn.DAL
2. Add > Existing Item...
3. Di den folder QuanLyQuanAn.DAL\Models
4. Chon tat ca file .cs > Add
5. Lam tuong tu voi folder QuanLyQuanAn.DAL\DAO
6. Rebuild Solution
```

### CACH 3: Dung PowerShell (AUTO)

Chay cac lenh nay trong PowerShell:

```powershell
cd C:\Users\HP\Source\Repos\QuanLyQuanAn

# Kiem tra cac file Models va DAO
Write-Host "=== CAC FILE MODELS ===" -ForegroundColor Green
Get-ChildItem -Path "QuanLyQuanAn.DAL\Models" -Filter "*.cs" -Recurse | Select-Object Name

Write-Host "`n=== CAC FILE DAO ===" -ForegroundColor Green
Get-ChildItem -Path "QuanLyQuanAn.DAL\DAO" -Filter "*.cs" -Recurse | Select-Object Name

# Backup .csproj
Copy-Item "QuanLyQuanAn.DAL\QuanLyQuanAn.DAL.csproj" "QuanLyQuanAn.DAL\QuanLyQuanAn.DAL.csproj.backup"

Write-Host "`n=== DONE ===" -ForegroundColor Yellow
Write-Host "Hay mo Visual Studio va reload project!"
```

## KIEM TRA

### Sau khi reload project, kiem tra:

1. **Solution Explorer:**
   - Expand QuanLyQuanAn.DAL
   - Phai thay folder Models/
   - Phai thay folder DAO/

2. **Build:**
   ```
   Ctrl + Shift + B
   ```
   Phai KHONG co loi CS0234

## DATABASE

Database da duoc tao thanh cong:
- ? Server: LAPTOP-9LR265B7\SQLEXPRESS01
- ? Database: QuanLyQuanAn
- ? So bang: 7
- ? User mac dinh: admin/admin

Chi can fix loi project roi chay app!

## FILE LOG

Kiem tra file log de dam bao database OK:
- `create-db.log` - Log tao database
- `fix-encoding.log` - Log fix encoding

## CONNECTION STRING

Da dung trong App.config:
```xml
<add name="QuanLyQuanAnDB" 
     connectionString="Data Source=LAPTOP-9LR265B7\SQLEXPRESS01;Initial Catalog=QuanLyQuanAn;Integrated Security=True" 
     providerName="System.Data.SqlClient" />
```

## TOM TAT

```
1. DATABASE: OK ?
2. CONNECTION STRING: OK ?  
3. PROJECT FILES: CAN FIX ?

=> Lam theo CACH 1 ben tren!
```

---

**Status:** Database READY, chi can fix project!
