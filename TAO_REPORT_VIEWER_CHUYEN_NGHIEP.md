# ? TAO BAO CAO THONG KE BANG REPORTVIEWER!

## ?? DA TAO FILES REPORT!

### ? FILES DA TAO

```
? Reports/BaoCaoHoaDonDataSet.xsd - DataSet definition
? Reports/BaoCaoHoaDon.rdlc - Report design  
? Install-ReportViewer.bat - Script cai dat
```

---

## ?? CACH CAI DAT REPORTVIEWER

### Buoc 1: Tai va Cai Dat ReportViewer

**Cach 1: NuGet Package Manager (Visual Studio)**

```
1. Mo Visual Studio
2. Tools > NuGet Package Manager > Manage NuGet Packages for Solution
3. Browse > Tim "Microsoft.ReportingServices.ReportViewerControl.Winforms"
4. Chon version 140.1000.523 (cho .NET Framework 4.7.2)
5. Chon project QuanLyQuanAn.GUI
6. Click Install
```

**Cach 2: Package Manager Console**

```powershell
Install-Package Microsoft.ReportingServices.ReportViewerControl.Winforms -Version 140.1000.523 -ProjectName QuanLyQuanAn.GUI
```

**Cach 3: Tai thu cong**

```
1. Download: https://www.nuget.org/packages/Microsoft.ReportingServices.ReportViewerControl.Winforms/140.1000.523
2. Giai nen .nupkg
3. Add Reference den: lib\net40\Microsoft.ReportViewer.WinForms.dll
```

---

## ?? TAO FORM VOI REPORTVIEWER

### Buoc 2: Tao Form ReportViewer

**Trong Visual Studio:**

```
1. Solution Explorer > QuanLyQuanAn.GUI
2. Chuot phai > Add > Windows Form
3. Ten: FormBaoCaoReport.cs
4. Click Add
```

### Buoc 3: Them ReportViewer Control

**Tu Toolbox:**

```
1. Mo FormBaoCaoReport trong Designer
2. View > Toolbox (Ctrl+Alt+X)
3. Tim "ReportViewer" trong Reporting tab
4. Neu khong co:
   - Chuot phai Toolbox > Choose Items
   - .NET Framework Components
   - Browse den Microsoft.ReportViewer.WinForms.dll
   - Check "ReportViewer"
   - OK
5. Keo ReportViewer vao form
6. Dock = Fill
```

---

## ?? CODE M?U

### FormBaoCaoReport.cs (Code Behind)

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.GUI
{
    public partial class FormBaoCaoReport : Form
    {
        private DateTime tuNgay;
        private DateTime denNgay;

        public FormBaoCaoReport()
        {
            InitializeComponent();
        }

        public FormBaoCaoReport(DateTime tuNgay, DateTime denNgay) : this()
        {
            this.tuNgay = tuNgay;
            this.denNgay = denNgay;
        }

        private void FormBaoCaoReport_Load(object sender, EventArgs e)
        {
            try
            {
                // Load report
                this.reportViewer1.LocalReport.ReportPath = "Reports\\BaoCaoHoaDon.rdlc";

                // Get data
                List<HoaDon> hoaDons = HoaDonBUS.Instance.GetByDate(tuNgay, denNgay);

                // Create DataTable for HoaDon
                DataTable dtHoaDon = new DataTable("HoaDon");
                dtHoaDon.Columns.Add("MaHoaDon", typeof(int));
                dtHoaDon.Columns.Add("MaBan", typeof(int));
                dtHoaDon.Columns.Add("TenBan", typeof(string));
                dtHoaDon.Columns.Add("NgayTao", typeof(DateTime));
                dtHoaDon.Columns.Add("TongTien", typeof(decimal));
                dtHoaDon.Columns.Add("GiamGia", typeof(decimal));
                dtHoaDon.Columns.Add("ThanhTien", typeof(decimal));
                dtHoaDon.Columns.Add("PhuongThucThanhToan", typeof(string));
                dtHoaDon.Columns.Add("TrangThai", typeof(string));

                decimal tongDoanhThu = 0;
                decimal tongGiamGia = 0;
                decimal tongThucThu = 0;
                int soHoaDon = 0;

                foreach (var hd in hoaDons)
                {
                    string tenBan = "";
                    try
                    {
                        var ban = BanBUS.Instance.GetByID(hd.MaBan);
                        tenBan = ban != null ? ban.TenBan : "N/A";
                    }
                    catch
                    {
                        tenBan = "N/A";
                    }

                    dtHoaDon.Rows.Add(
                        hd.MaHoaDon,
                        hd.MaBan,
                        tenBan,
                        hd.NgayTao,
                        hd.TongTien,
                        hd.GiamGia,
                        hd.ThanhTien,
                        hd.PhuongThucThanhToan ?? "Ti?n m?t",
                        hd.TrangThai
                    );

                    if (hd.TrangThai == "?ã thanh toán")
                    {
                        tongDoanhThu += hd.TongTien;
                        tongGiamGia += hd.GiamGia;
                        tongThucThu += hd.ThanhTien;
                        soHoaDon++;
                    }
                }

                // Create DataTable for ThongKe
                DataTable dtThongKe = new DataTable("ThongKe");
                dtThongKe.Columns.Add("TuNgay", typeof(string));
                dtThongKe.Columns.Add("DenNgay", typeof(string));
                dtThongKe.Columns.Add("SoHoaDon", typeof(int));
                dtThongKe.Columns.Add("TongGiamGia", typeof(decimal));
                dtThongKe.Columns.Add("TongDoanhThu", typeof(decimal));
                dtThongKe.Columns.Add("TongThucThu", typeof(decimal));

                dtThongKe.Rows.Add(
                    tuNgay.ToString("dd/MM/yyyy"),
                    denNgay.ToString("dd/MM/yyyy"),
                    soHoaDon,
                    tongGiamGia,
                    tongDoanhThu,
                    tongThucThu
                );

                // Create ReportDataSources
                ReportDataSource rdsHoaDon = new ReportDataSource("HoaDonDataSet", dtHoaDon);
                ReportDataSource rdsThongKe = new ReportDataSource("ThongKeDataSet", dtThongKe);

                // Clear and add data sources
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.DataSources.Add(rdsHoaDon);
                this.reportViewer1.LocalReport.DataSources.Add(rdsThongKe);

                // Set parameters
                ReportParameter[] parameters = new ReportParameter[]
                {
                    new ReportParameter("TuNgay", tuNgay.ToString("dd/MM/yyyy")),
                    new ReportParameter("DenNgay", denNgay.ToString("dd/MM/yyyy"))
                };
                this.reportViewer1.LocalReport.SetParameters(parameters);

                // Refresh report
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("L?i khi t?i báo cáo: " + ex.Message, "L?i",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
```

### FormBaoCaoReport.Designer.cs

```csharp
namespace QuanLyQuanAn.GUI
{
    partial class FormBaoCaoReport
    {
        private System.ComponentModel.IContainer components = null;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1200, 700);
            this.reportViewer1.TabIndex = 0;
            // 
            // FormBaoCaoReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.reportViewer1);
            this.Name = "FormBaoCaoReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo Cáo Hóa ??n - ReportViewer";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormBaoCaoReport_Load);
            this.ResumeLayout(false);
        }
    }
}
```

---

## ?? SU DUNG REPORT

### Cap nhat FormBaoCaoThongKe

**Them nut "Xem Report":**

```csharp
private void btnXemReport_Click(object sender, EventArgs e)
{
    try
    {
        DateTime tuNgay = dtpTuNgay.Value.Date;
        DateTime denNgay = dtpDenNgay.Value.Date;

        FormBaoCaoReport formReport = new FormBaoCaoReport(tuNgay, denNgay);
        formReport.ShowDialog();
    }
    catch (Exception ex)
    {
        MessageBox.Show("L?i: " + ex.Message, "L?i",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

---

## ?? TINH NANG REPORTVIEWER

### Tich Hop San

```
? Print - In truc tiep
? Export PDF - Xuat PDF
? Export Excel - Xuat Excel
? Export Word - Xuat Word
? Zoom - Phong to/thu nho
? Page navigation - Chuyen trang
? Find - Tim kiem trong bao cao
```

### Giao Dien Chuyen Nghiep

```
? Toolbar san co
? Print preview
? Multi-page support
? Professional layout
? Customizable parameters
```

---

## ?? BAO CAO MAU

### Layout Report

```
??????????????????????????????????????????
?  BAO CAO THONG KE HOA DON             ? ? Title (20pt, Bold)
?  01/10/2024 ? 22/10/2024              ? ? Date range
??????????????????????????????????????????
?  Thong Ke Tong Hop                    ? ? Stats box
?  So hoa don: 50                       ?
?  Tong giam gia: 500,000 ?             ?
?  Tong doanh thu: 5,000,000 ?          ?
?  Tong thuc thu: 4,500,000 ?           ?
??????????????????????????????????????????
?  Ma?Ban?Ngay Gio  ?Tong?Giam?Thanh?TT? ? Table header
?  ?????????????????????????????????????
?  19?B01?21/10 ...? 0  ? 0  ?  0  ?? ? ? Data rows
?  20?B02?22/10 ...?150k?10k ?140k ?? ?
?  ...                                  ?
??????????????????????????????????????????
?  In ngay: 22/10/2024 - Trang 1/3     ? ? Footer
??????????????????????????????????????????
```

---

## ? CHECKLIST

- [x] Tao BaoCaoHoaDonDataSet.xsd
- [x] Tao BaoCaoHoaDon.rdlc
- [x] Tao Install-ReportViewer.bat
- [ ] Cai dat ReportViewer package
- [ ] Tao FormBaoCaoReport
- [ ] Them ReportViewer control
- [ ] Viet code load data
- [ ] Test bao cao

---

## ?? KET LUAN

### REPORT CHUYEN NGHIEP!

```
RDLC Report ? + ReportViewer ? + Export PDF/Excel ? = PERFECT! ??
```

### BUOC TIEP THEO:

```
1. Chay Install-ReportViewer.bat (hoac cai qua Visual Studio)
2. Tao FormBaoCaoReport theo code mau
3. Cap nhat FormBaoCaoThongKe them nut "Xem Report"
4. Test va export PDF/Excel
5. Wow! ??
```

---

## ?? UU DIEM REPORTVIEWER

### So voi DataGridView:

```
DataGridView:
? Khong co export PDF built-in
? Khong co print preview
? Layout don gian
? Phai code xu ly export

ReportViewer:
? Export PDF/Excel/Word built-in
? Print preview chuyen nghiep
? Layout phuc tap, dep
? Toolbar day du tinh nang
? Pagination tu dong
? Parameters support
```

---

**?? DA TAO REPORT RDLC CHUYEN NGHIEP!** ??

**Phien ban:** 6.0.0 - PROFESSIONAL RDLC REPORT
**Ngay:** 2024
**Trang thai:** ? **REPORT DESIGN READY!**

---

**? Cai ReportViewer va tao form theo huong dan! ?**
