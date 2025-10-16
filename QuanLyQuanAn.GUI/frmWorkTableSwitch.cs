using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL.Models;
using System.Linq;

namespace QuanLyQuanAn.GUI
{
    /// <summary>
    /// Form quản lý đổi bàn làm việc - Hiển thị các bàn có hóa đơn chưa thanh toán
    /// </summary>
    public partial class frmWorkTableSwitch : Form
    {
        private List<Ban> danhSachBanCoHoaDon;
        private FlowLayoutPanel flpBan;
        private Label lblTitle;
        private Button btnTatCa;

        public int SelectedTableID { get; private set; }
        public string SelectedTableName { get; private set; }

        public frmWorkTableSwitch()
        {
            InitializeComponent();
            LoadTablesWithOrders();
        }

        private void InitializeComponent()
        {
            this.flpBan = new FlowLayoutPanel();
            this.lblTitle = new Label();
            this.btnTatCa = new Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.BackColor = Color.FromArgb(70, 130, 180);
            this.lblTitle.Dock = DockStyle.Top;
            this.lblTitle.Font = new Font("Arial", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Height = 60;
            this.lblTitle.Text = "🔄 ĐỔI BÀN LÀM VIỆC\nChọn bàn cần phục vụ";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // btnTatCa
            this.btnTatCa.BackColor = Color.FromArgb(100, 180, 100);
            this.btnTatCa.Dock = DockStyle.Bottom;
            this.btnTatCa.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.btnTatCa.ForeColor = Color.White;
            this.btnTatCa.Height = 60;
            this.btnTatCa.Text = "📋 Xem tất cả bàn (kể cả trống)";
            this.btnTatCa.FlatStyle = FlatStyle.Flat;
            this.btnTatCa.Cursor = Cursors.Hand;
            this.btnTatCa.Click += btnTatCa_Click;

            // flpBan
            this.flpBan.AutoScroll = true;
            this.flpBan.BackColor = Color.White;
            this.flpBan.Dock = DockStyle.Fill;
            this.flpBan.Padding = new Padding(10);

            // frmWorkTableSwitch
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 650);
            this.Controls.Add(this.flpBan);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnTatCa);
            this.Name = "frmWorkTableSwitch";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Đổi bàn làm việc";
            this.ResumeLayout(false);
        }

        private void LoadTablesWithOrders()
        {
            try
            {
                flpBan.Controls.Clear();
                danhSachBanCoHoaDon = new List<Ban>();

                // Lấy tất cả bàn
                var tatCaBan = BanBUS.Instance.GetAll();

                // ✅ SỬA: Lọc các bàn có hóa đơn chưa thanh toán VÀ có món ăn
                foreach (var ban in tatCaBan)
                {
                    var hoaDon = HoaDonBUS.Instance.GetUnpaidByTable(ban.MaBan);
                    
                    // ✅ THÊM: Kiểm tra hóa đơn có món ăn không
                    if (hoaDon != null)
                    {
                        var chiTiets = HoaDonBUS.Instance.GetChiTietHoaDon(hoaDon.MaHoaDon);
                        
                        // Chỉ hiển thị bàn có món ăn
                        if (chiTiets != null && chiTiets.Count > 0)
                        {
                            danhSachBanCoHoaDon.Add(ban);
                            Panel pnlBan = CreateTablePanel(ban, hoaDon);
                            flpBan.Controls.Add(pnlBan);
                        }
                        else
                        {
                            // ✅ THÊM: Nếu hóa đơn không có món, xóa luôn hóa đơn
                            try
                            {
                                HoaDonBUS.Instance.XoaHoaDon(hoaDon.MaHoaDon);
                                BanBUS.Instance.UpdateStatus(ban.MaBan, "Trống", null);
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Lỗi xóa hóa đơn trống: {ex.Message}");
                            }
                        }
                    }
                }

                if (danhSachBanCoHoaDon.Count == 0)
                {
                    Label lblEmpty = new Label
                    {
                        Text = "📭 Hiện không có bàn nào đang phục vụ\n\nClick nút bên dưới để chọn bàn mới",
                        Font = new Font("Arial", 14F, FontStyle.Regular),
                        ForeColor = Color.Gray,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Fill
                    };
                    flpBan.Controls.Add(lblEmpty);
                }
                else
                {
                    lblTitle.Text = $"🔄 ĐỔI BÀN LÀM VIỆC\n{danhSachBanCoHoaDon.Count} bàn đang phục vụ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách bàn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateTablePanel(Ban ban, HoaDon hoaDon)
        {
            Panel pnl = new Panel
            {
                Width = 200,
                Height = 200,
                Margin = new Padding(10),
                Cursor = Cursors.Hand,
                Tag = ban,
                BackColor = Color.FromArgb(220, 100, 100) // Đỏ - Đang có khách
            };

            pnl.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(Color.White, 3), 0, 0, pnl.Width - 1, pnl.Height - 1);
            };

            // Icon bàn
            Label lblIcon = new Label
            {
                Text = "🍽️",
                Font = new Font("Segoe UI Emoji", 24),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            // Tên bàn
            Label lblTenBan = new Label
            {
                Text = ban.TenBan,
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 35
            };

            // Số món
            int soMon = HoaDonBUS.Instance.GetChiTietHoaDon(hoaDon.MaHoaDon).Count;
            Label lblSoMon = new Label
            {
                Text = $"📝 {soMon} món",
                Font = new Font("Arial", 11),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30
            };

            // Tổng tiền
            Label lblTongTien = new Label
            {
                Text = $"💰 {hoaDon.TongTien:#,##0}đ",
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Yellow,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 35
            };

            // Giờ vào
            Label lblGioVao = new Label
            {
                Text = ban.GioVao.HasValue ? $"⏰ {ban.GioVao.Value:HH:mm}" : "",
                Font = new Font("Arial", 10),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30
            };

            // Thời gian phục vụ
            if (ban.GioVao.HasValue)
            {
                TimeSpan thoiGian = DateTime.Now - ban.GioVao.Value;
                Label lblThoiGian = new Label
                {
                    Text = $"⌛ {(int)thoiGian.TotalMinutes} phút",
                    Font = new Font("Arial", 9),
                    ForeColor = Color.LightGray,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Top,
                    Height = 25
                };
                pnl.Controls.Add(lblThoiGian);
            }

            pnl.Controls.Add(lblGioVao);
            pnl.Controls.Add(lblTongTien);
            pnl.Controls.Add(lblSoMon);
            pnl.Controls.Add(lblTenBan);
            pnl.Controls.Add(lblIcon);

            // Hover effect
            Color bgColor = pnl.BackColor;
            pnl.MouseEnter += (s, e) =>
            {
                pnl.BackColor = Color.FromArgb(Math.Min(255, bgColor.R + 20),
                                               Math.Min(255, bgColor.G + 20),
                                               Math.Min(255, bgColor.B + 20));
            };
            pnl.MouseLeave += (s, e) => { pnl.BackColor = bgColor; };

            // Click event
            pnl.Click += (s, e) =>
            {
                SelectedTableID = ban.MaBan;
                SelectedTableName = ban.TenBan;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            // Click event cho các controls con
            foreach (Control ctrl in pnl.Controls)
            {
                ctrl.Click += (s, e) =>
                {
                    SelectedTableID = ban.MaBan;
                    SelectedTableName = ban.TenBan;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                };
            }

            return pnl;
        }

        private void btnTatCa_Click(object sender, EventArgs e)
        {
            // ✅ SỬA: Mở form chọn tất cả bàn và đóng form hiện tại
            try
            {
                // Ẩn form hiện tại trước
                this.Hide();
                
                using (frmTableManagement frmTable = new frmTableManagement())
                {
                    frmTable.Text = "Chọn bàn mới";
                    
                    if (frmTable.ShowDialog() == DialogResult.OK)
                    {
                        SelectedTableID = frmTable.SelectedTableID;
                        SelectedTableName = frmTable.SelectedTableName;
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        // ✅ Nếu user Cancel, hiện lại form đổi bàn
                        this.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                this.Show(); // Đảm bảo form được hiện lại nếu có lỗi
                MessageBox.Show($"Lỗi khi chọn bàn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
