# 🍽️ QuanLyQuanAn - Restaurant Management System
**Hệ Thống Quản Lý Quán Ăn - All-In-One Documentation**

---

## 📋 MỤC LỤC
1. [Tổng Quan Dự Án](#tổng-quan-dự-án)
2. [Cấu Trúc Thư Mục](#cấu-trúc-thư-mục)
3. [Các Lớp & Thành Phần](#các-lớp--thành-phần)
4. [Hướng Dẫn Build & Run](#hướng-dẫn-build--run)
5. [Database Setup](#database-setup)
6. [Troubleshooting](#troubleshooting)

---

## 🎯 TỔNG QUAN DỰ ÁN

### Thông Tin Cơ Bản
| Thuộc Tính | Giá Trị |
|---|---|
| **Tên Dự Án** | Quản Lý Quán Ăn (Restaurant Management) |
| **Framework** | .NET Framework 4.7.2 |
| **Ngôn Ngữ** | C# |
| **Loại** | WinForms Desktop Application |
| **Database** | SQL Server |
| **Architecture** | 3-Layer (DAL - BUS - GUI) |
| **Repository** | https://github.com/MingC2704/QuanLyQuanAn |
| **Branch** | update-cua-Cuong |

### Chức Năng Chính
- 👤 Quản lý người dùng & đăng nhập
- 🍽️ Quản lý menu (Danh mục, Món ăn)
- 🪑 Quản lý bàn ăn
- 💰 Bán hàng & Hóa đơn
- 📊 Báo cáo & Thống kê
- 📈 Xuất báo cáo (RDLC)

---

## 📁 CẤU TRÚC THƯ MỤC

```
QuanLyQuanAn/
│
├── 📦 QuanLyQuanAn.DAL/         ← DATA ACCESS LAYER (Lớp Truy Cập Dữ Liệu)
│   ├── Models/                # Các lớp Entity
│   │   ├── Ban.cs          # Bàn ăn
│   │   ├── MonAn.cs       # Món ăn
│   │   ├── HoaDon.cs              # Hóa đơn
│   │   ├── ChiTietHoaDon.cs          # Chi tiết hóa đơn
│   │   ├── KhachHang.cs     # Khách hàng
│   │   ├── DanhMuc.cs          # Danh mục
│   │   └── User.cs     # Người dùng
│   ├── DAO/       # Data Access Objects (CRUD)
│ │   ├── BanDAO.cs
│   │   ├── MonAnDAO.cs
│   │ ├── HoaDonDAO.cs
│   │   ├── ChiTietHoaDonDAO.cs
│   │   ├── KhachHangDAO.cs
│   │   ├── DanhMucDAO.cs
│   │   └── UserDAO.cs
│   ├── DatabaseHelper.cs             # Quản lý kết nối Database
│   ├── Properties/AssemblyInfo.cs
│ └── QuanLyQuanAn.DAL.csproj
│
├── 📦 QuanLyQuanAn.BUS/              ← BUSINESS LOGIC LAYER (Lớp Logic Kinh Doanh)
│   ├── BanBUS.cs     # Logic quản lý bàn
│   ├── MonAnBUS.cs              # Logic quản lý món ăn
│   ├── HoaDonBUS.cs # Logic hóa đơn
│   ├── ChiTietHoaDonBUS.cs      # Logic chi tiết hóa đơn
│   ├── KhachHangBUS.cs   # Logic khách hàng
│   ├── DanhMucBUS.cs # Logic danh mục
│   ├── UserBUS.cs     # Logic người dùng
│   ├── Properties/AssemblyInfo.cs
│   └── QuanLyQuanAn.BUS.csproj
│
├── 📦 QuanLyQuanAn.GUI/    ← PRESENTATION LAYER (Giao Diện Người Dùng)
│   ├── FormLogin.cs  # Form Đăng Nhập
│   ├── FormDangKi.cs       # Form Đăng Ký
│   ├── FormMain.cs                   # Form Chính
│   ├── FormBanHang.cs         # Form Bán Hàng (POS)
│   ├── FormQLBAN.cs    # Form Quản Lý Bàn
│   ├── FormQLMonAn.cs       # Form Quản Lý Món Ăn
│   ├── FormQLDanhMuc.cs              # Form Quản Lý Danh Mục
│   ├── FormBaoCaoThongKe.cs          # Form Báo Cáo & Thống Kê
│   ├── FormReport.cs            # Form Hiển Thị Báo Cáo
│   ├── FormThongKe.cs            # Form Thống Kê
│   ├── Program.cs      # Entry Point (Main)
│   ├── App.config    # Cấu hình ứng dụng
│   ├── Reports/ # Các file báo cáo RDLC
│   │   ├── BaoCaoHoaDon.rdlc         # Báo cáo hóa đơn chính
│   │   ├── BaoCaoHoaDon_Simple.rdlc  # Báo cáo hóa đơn đơn giản
│   │   ├── BaoCaoHoaDon_Backup.rdlc
││   ├── BaoCaoHoaDon_Old.rdlc
│   │   ├── HoaDonDataSet.xsd
│   │   └── BaoCaoHoaDonDataSet.xsd
│   ├── Properties/            # Cấu hình project
│   │   ├── AssemblyInfo.cs
│   │   ├── Resources.resx
│   │   └── Settings.settings
│   ├── bin/Debug/# Output sau build (Generated)
│   ├── obj/           # Build artifacts (Generated)
│   └── QuanLyQuanAn.GUI.csproj
│
├── 📂 packages/        # NuGet Packages
│   ├── Microsoft.SqlServer.Types.14.0.314.76/
│   └── Microsoft.ReportingServices.ReportViewerControl.Winforms.150.1652.0/
│
├── 📂 Database/    # Database Files
│   └── ... (SQL scripts, backup files)
│
├── 📂 .github/       # GitHub Actions / CI-CD
│   └── workflows/
│
├── QuanLyQuanAn.sln        # Solution File (Visual Studio)
├── packages.config          # NuGet Dependencies
├── .gitignore # Git ignore rules
├── .gitattributes           # Git attributes
├── README.md        # Documentation chính
├── Database_QuanLyQuanAn.sql # Database schema & data
├── Database_QuanLyQuanAn_Fixed.sql   # Fixed version
├── SetupLocalDB.bat               # Setup LocalDB script
└── Install-ReportViewer.bat   # Install Report Viewer
```

---

## 🔧 CÁC LỚP & THÀNH PHẦN

### 1️⃣ DATA ACCESS LAYER (DAL) - QuanLyQuanAn.DAL
**Chức năng:** Quản lý tất cả các thao tác với database

| File/Folder | Mô Tả |
|---|---|
| **Models/** | Các lớp entity đại diện cho bảng trong database |
| Ban.cs | Bảng Bàn ăn (TableID, TableName, Status) |
| MonAn.cs | Bảng Món ăn (DishID, DishName, Price, Category) |
| HoaDon.cs | Bảng Hóa đơn (InvoiceID, TableID, Date, Total) |
| ChiTietHoaDon.cs | Bảng Chi tiết hóa đơn (InvoiceDetailID, DishID, Qty) |
| KhachHang.cs | Bảng Khách hàng (CustomerID, Name, Phone) |
| DanhMuc.cs | Bảng Danh mục (CategoryID, CategoryName) |
| User.cs | Bảng Người dùng (UserID, Username, Password) |
| **DAO/** | Data Access Objects - Thực hiện CRUD |
| *DAO.cs | Mỗi DAO quản lý CRUD cho một entity |
| **DatabaseHelper.cs** | Kết nối Database, execute queries |

### 2️⃣ BUSINESS LOGIC LAYER (BUS) - QuanLyQuanAn.BUS
**Chức năng:** Xử lý logic kinh doanh, validation, calculations

| File | Mô Tả |
|---|---|
| BanBUS.cs | Validate bàn, kiểm tra trạng thái, cập nhật |
| MonAnBUS.cs | Validate món ăn, tính giá, kiểm tra tồn kho |
| HoaDonBUS.cs | Validate hóa đơn, tính tổng, kiểm tra discount |
| KhachHangBUS.cs | Validate khách, tính loyalty points |
| DanhMucBUS.cs | Validate danh mục, kiểm tra trùng lặp |
| UserBUS.cs | Validate user, mã hóa password, check permission |

### 3️⃣ PRESENTATION LAYER (GUI) - QuanLyQuanAn.GUI
**Chức năng:** Giao diện người dùng WinForms

| Form | Chức Năng |
|---|---|
| **FormLogin.cs** | Đăng nhập hệ thống |
| **FormDangKi.cs** | Đăng ký tài khoản mới |
| **FormMain.cs** | Dashboard chính, menu chính |
| **FormBanHang.cs** | Point of Sale (POS) - Bán hàng trực tiếp |
| **FormQLBAN.cs** | Quản lý bàn ăn (Add/Edit/Delete) |
| **FormQLMonAn.cs** | Quản lý menu dishes |
| **FormQLDanhMuc.cs** | Quản lý categories |
| **FormBaoCaoThongKe.cs** | Báo cáo & thống kê |
| **FormReport.cs** | Hiển thị báo cáo chi tiết |
| **FormThongKe.cs** | Trang thống kê |

**Reports (RDLC):**
- BaoCaoHoaDon.rdlc - Báo cáo hóa đơn chính
- BaoCaoHoaDon_Simple.rdlc - Version đơn giản
- Các file .xsd là DataSet schema

---

## 🚀 HƯỚNG DẪN BUILD & RUN

### ✅ Yêu Cầu
- Visual Studio 2019+ hoặc MSBuild
- .NET Framework 4.7.2
- SQL Server (LocalDB hoặc Server)
- Report Viewer Runtime

### 🔨 Build Project

**Cách 1: Visual Studio**
```bash
1. Mở file: QuanLyQuanAn.sln
2. Build > Build Solution (Ctrl+Shift+B)
3. Hoặc: Build > Rebuild Solution
```

**Cách 2: Command Line**
```bash
cd C:\Users\hackersike123\Source\Repos\QuanLyQuanAn
msbuild QuanLyQuanAn.sln /t:Build
msbuild QuanLyQuanAn.sln /t:Clean,Build
```

### ▶️ Run Application

**Cách 1: Visual Studio**
```
F5 hoặc Debug > Start Debugging
```

**Cách 2: Command Line**
```bash
QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe
```

### 📊 Output
```
QuanLyQuanAn.DAL\bin\Debug\QuanLyQuanAn.DAL.dll
QuanLyQuanAn.BUS\bin\Debug\QuanLyQuanAn.BUS.dll
QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe
```

---

## 💾 DATABASE SETUP

### 📋 Database Files
- **Database_QuanLyQuanAn.sql** - Schema & sample data
- **Database_QuanLyQuanAn_Fixed.sql** - Fixed version with corrections

### 🔌 Connection String (App.config)
```xml
<connectionStrings>
  <add name="DefaultConnection" 
       connectionString="Server=localhost\SQLEXPRESS;Database=QuanLyQuanAn;Trusted_Connection=true;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 📝 Setup Steps

**Step 1: Tạo Database**
```bash
# Dùng script SetupLocalDB.bat
SetupLocalDB.bat

# Hoặc manual bằng SQL Server Management Studio
sqlcmd -S .\SQLEXPRESS -i Database_QuanLyQuanAn.sql
```

**Step 2: Verify Connection**
- Mở Visual Studio
- Build project
- Nếu build success → Database OK
- Nếu lỗi connection → Check connection string

**Step 3: Run Application**
```bash
QuanLyQuanAn.GUI\bin\Debug\QuanLyQuanAn.exe
```

### 🗄️ Database Schema
```sql
-- Main Tables
CREATE TABLE DanhMuc (CategoryID, CategoryName, ...)
CREATE TABLE MonAn (DishID, DishName, Price, CategoryID, ...)
CREATE TABLE Ban (TableID, TableName, Status, ...)
CREATE TABLE User (UserID, Username, Password, Role, ...)
CREATE TABLE KhachHang (CustomerID, CustomerName, Phone, ...)
CREATE TABLE HoaDon (InvoiceID, TableID, Date, Total, ...)
CREATE TABLE ChiTietHoaDon (DetailID, InvoiceID, DishID, Qty, ...)
```

---

## 📦 DEPENDENCIES (NuGet Packages)

| Package | Version | Mục Đích |
|---|---|---|
| Microsoft.SqlServer.Types | 14.0.314.76 | SQL Server spatial data types |
| Microsoft.ReportingServices.ReportViewerControl.Winforms | 150.1652.0 | RDLC Report Viewer |

**Cài đặt** (nếu cần):
```bash
Install-Package Microsoft.SqlServer.Types -Version 14.0.314.76
Install-Package Microsoft.ReportingServices.ReportViewerControl.Winforms -Version 150.1652.0
```

---

## 🐛 TROUBLESHOOTING

### ❌ Lỗi Build
**Error: MSB3030 - Could not copy file**
```
Giải pháp: Xoá thư mục bin/, obj/ và rebuild
```

**Error: System.Data.SqlClient not found**
```
Giải pháp: Cài đặt Microsoft.SqlServer.Types NuGet package
```

### ❌ Lỗi Runtime
**Error: Connection to server failed**
```
1. Kiểm tra connection string trong App.config
2. Verify SQL Server running: services.msc
3. Kiểm tra database tồn tại
```

**Error: Report Viewer not found**
```
1. Chạy: Install-ReportViewer.bat
2. Hoặc cài đặt Report Viewer 2015+ từ Microsoft
```

### ❌ Lỗi Database
**Không tìm bảng**
```
1. Chạy: SetupLocalDB.bat
2. Chạy script: Database_QuanLyQuanAn.sql
3. Verify tables: SELECT * FROM INFORMATION_SCHEMA.TABLES
```

---

## 🎓 ARCHITECTURE FLOW

```
┌─────────────────────────────────────────────────┐
│        USER INTERFACE (GUI)             │
│  FormLogin → FormMain → FormBanHang/QL*         │
└─────────────────┬───────────────────────────────┘
   │
┌─────────────────▼───────────────────────────────┐
│      BUSINESS LOGIC LAYER (BUS)                 │
│  Validation, Calculations, Business Rules       │
│  BanBUS, MonAnBUS, HoaDonBUS, UserBUS...       │
└─────────────────┬───────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────┐
│   DATA ACCESS LAYER (DAL) │
│  CRUD Operations, Database Queries          │
│  BanDAO, MonAnDAO, HoaDonDAO, UserDAO...       │
└─────────────────┬───────────────────────────────┘
            │
┌─────────────────▼───────────────────────────────┐
│         SQL SERVER DATABASE  │
│  Tables: Ban, MonAn, HoaDon, User, DanhMuc...  │
└─────────────────────────────────────────────────┘
```

---

## 📱 USAGE EXAMPLES

### Đăng Nhập
1. Chạy ứng dụng
2. Nhập username/password
3. Click "Đăng Nhập"

### Bán Hàng
1. FormMain → "Bán Hàng" button
2. Chọn bàn
3. Thêm món ăn
4. Tính tiền & thanh toán
5. In hóa đơn

### Quản Lý Menu
1. FormMain → "Quản Lý Món Ăn"
2. Add/Edit/Delete dishes
3. Quản lý danh mục

### Báo Cáo
1. FormMain → "Báo Cáo & Thống Kê"
2. Chọn khoảng thời gian
3. Xem báo cáo/Export

---

## 📞 SUPPORT

- **Repository:** https://github.com/MingC2704/QuanLyQuanAn
- **Branch:** update-cua-Cuong
- **Issue:** Report tại GitHub Issues
- **Documentation:** File này chứa đầy đủ info

---

## ✨ LAST UPDATED
- **Date:** Oct 25, 2025
- **Build Status:** ✅ Successfully Cleaned & Organized
- **All-In-One File:** ✅ Complete

**Mọi thông tin cần thiết đều có trong file này! 🎉**
