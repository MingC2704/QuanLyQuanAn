using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.GUI
{
    public partial class frmTableManagement : Form
    {
        private List<Ban> danhSachBan;
        private FlowLayoutPanel flpBan;

        public int SelectedTableID { get; private set; }
        public string SelectedTableName { get; private set; }

        public frmTableManagement()
        {
            InitializeComponent();
            LoadTables();
        }

        private void InitializeComponent()
        {
            this.flpBan = new FlowLayoutPanel();
            this.SuspendLayout();

            // flpBan
            this.flpBan.AutoScroll = true;
            this.flpBan.Dock = DockStyle.Fill;
            this.flpBan.Location = new Point(0, 0);
            this.flpBan.Name = "flpBan";
            this.flpBan.Padding = new Padding(10);
            this.flpBan.Size = new Size(800, 600);
            this.flpBan.TabIndex = 0;

            // frmTableManagement
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 600);
            this.Controls.Add(this.flpBan);
            this.Name = "frmTableManagement";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Chọn Bàn";
            this.ResumeLayout(false);
        }

        private void LoadTables()
        {
            try
            {
                flpBan.Controls.Clear();
                danhSachBan = BanBUS.Instance.GetAll();

                foreach (var ban in danhSachBan)
                {
                    Panel pnlBan = CreateTablePanel(ban);
                    flpBan.Controls.Add(pnlBan);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách bàn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateTablePanel(Ban ban)
        {
            Panel pnl = new Panel
            {
                Width = 180,
                Height = 160,
                Margin = new Padding(10),
                Cursor = Cursors.Hand,
                Tag = ban
            };

            // Màu sắc theo trạng thái
            Color bgColor;
            Color textColor = Color.White;

            switch (ban.TrangThai.ToLower())
            {
                case "trống":
                    bgColor = Color.FromArgb(100, 180, 100); // Xanh lá
                    break;
                case "có khách":
                    bgColor = Color.FromArgb(220, 100, 100); // Đỏ
                    break;
                case "đã đặt":
                    bgColor = Color.FromArgb(255, 180, 50); // Cam
                    break;
                default:
                    bgColor = Color.Gray;
                    break;
            }

            pnl.BackColor = bgColor;
            pnl.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(Color.White, 2), 0, 0, pnl.Width - 1, pnl.Height - 1);
            };

            // Label tên bàn
            Label lblTenBan = new Label
            {
                Text = ban.TenBan,
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = textColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };

            // Label trạng thái
            Label lblTrangThai = new Label
            {
                Text = ban.TrangThai,
                Font = new Font("Arial", 12, FontStyle.Regular),
                ForeColor = textColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            // Label số chỗ ngồi
            Label lblSoChoNgoi = new Label
            {
                Text = $"{ban.SoChoNgoi} chỗ",
                Font = new Font("Arial", 10, FontStyle.Regular),
                ForeColor = textColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30
            };

            // Label giờ vào
            Label lblGioVao = new Label
            {
                Text = ban.GioVao.HasValue ? ban.GioVao.Value.ToString("HH:mm") : "",
                Font = new Font("Arial", 9, FontStyle.Regular),
                ForeColor = textColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30
            };

            pnl.Controls.Add(lblGioVao);
            pnl.Controls.Add(lblSoChoNgoi);
            pnl.Controls.Add(lblTrangThai);
            pnl.Controls.Add(lblTenBan);

            // Hover effect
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

        public void RefreshTables()
        {
            LoadTables();
        }
    }
}
