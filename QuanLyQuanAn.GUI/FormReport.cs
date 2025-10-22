using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.GUI
{
    public partial class FormReport : Form
    {
        private DateTime tuNgay;
        private DateTime denNgay;

        public FormReport()
        {
            InitializeComponent();
            
            // Set default date range (current month)
            tuNgay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            denNgay = DateTime.Now;
            
            // Update DateTimePicker
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dddd,  MMMM   dd, yyyy";
        }

        private void FormReport_Load(object sender, EventArgs e)
        {
            try
            {
                LoadReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReport()
        {
            try
            {
                // Check if report file exists
                string reportPath = System.IO.Path.Combine(Application.StartupPath, "Reports", "BaoCaoHoaDon.rdlc");
                
                if (!System.IO.File.Exists(reportPath))
                {
                    MessageBox.Show("Không tìm thấy file báo cáo: " + reportPath, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Set report path
                this.reportViewer1.LocalReport.ReportPath = reportPath;

                // Get data from database
                DateTime selectedDate = dateTimePicker1.Value.Date;
                DateTime fromDate = new DateTime(selectedDate.Year, selectedDate.Month, 1);
                DateTime toDate = selectedDate.Date.AddDays(1).AddSeconds(-1);

                List<HoaDon> hoaDons = HoaDonBUS.Instance.GetByDate(fromDate, toDate);

                // Filter by search text if any
                string searchText = txtbSearch.Text.Trim();
                if (!string.IsNullOrEmpty(searchText))
                {
                    hoaDons = hoaDons.FindAll(hd => 
                        hd.MaHoaDon.ToString().Contains(searchText) ||
                        hd.MaBan.ToString().Contains(searchText)
                    );
                }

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
                        hd.PhuongThucThanhToan ?? "Tiền mặt",
                        hd.TrangThai
                    );

                    // Calculate totals (only for paid invoices)
                    if (hd.TrangThai == "Đã thanh toán")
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
                    fromDate.ToString("dd/MM/yyyy"),
                    toDate.ToString("dd/MM/yyyy"),
                    soHoaDon,
                    tongGiamGia,
                    tongDoanhThu,
                    tongThucThu
                );

                // Clear old data sources
                this.reportViewer1.LocalReport.DataSources.Clear();

                // Add new data sources
                ReportDataSource rdsHoaDon = new ReportDataSource("HoaDonDataSet", dtHoaDon);
                ReportDataSource rdsThongKe = new ReportDataSource("ThongKeDataSet", dtThongKe);

                this.reportViewer1.LocalReport.DataSources.Add(rdsHoaDon);
                this.reportViewer1.LocalReport.DataSources.Add(rdsThongKe);

                // Try to set parameters (skip if report doesn't have parameters)
                try
                {
                    // Check if report has parameters
                    var reportParams = this.reportViewer1.LocalReport.GetParameters();
                    if (reportParams != null && reportParams.Count > 0)
                    {
                        List<ReportParameter> parameters = new List<ReportParameter>();
                        
                        // Only add parameters that exist in report
                        foreach (var param in reportParams)
                        {
                            if (param.Name == "TuNgay")
                                parameters.Add(new ReportParameter("TuNgay", fromDate.ToString("dd/MM/yyyy")));
                            else if (param.Name == "DenNgay")
                                parameters.Add(new ReportParameter("DenNgay", toDate.ToString("dd/MM/yyyy")));
                        }
                        
                        if (parameters.Count > 0)
                            this.reportViewer1.LocalReport.SetParameters(parameters);
                    }
                }
                catch
                {
                    // Ignore parameter errors - report will work without parameters
                }

                // Refresh report
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load báo cáo: " + ex.Message + "\n\n" + ex.StackTrace, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtbSearch_TextChanged(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            LoadReport();
        }
    }
}
