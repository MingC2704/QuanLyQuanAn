namespace QuanLyQuanAn.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlCenter;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.ListView lvOrderList;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Label lblBan;
        private System.Windows.Forms.Label lblTongTienLabel;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblGiamGiaLabel;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.Label lblThanhToanLabel;
        private System.Windows.Forms.Label lblThanhToan;
        private System.Windows.Forms.Button btnThanhToan;

        // Món ăn buttons
        private System.Windows.Forms.Button btnGoiCuon, btnNemRan, btnSaLach, btnGoiNgo;
        private System.Windows.Forms.Button btnComChien, btnMi, btnPho, btnBanhMi;
        private System.Windows.Forms.Button btnBanhNgot, btnKemDaBao, btnTraCaPhe, btnBanhBaoSuon;
        private System.Windows.Forms.Button btnBia, btnNuocNgot;

        // Bàn phím số
        private System.Windows.Forms.Button btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9;
        private System.Windows.Forms.Button btnXoa, btnGiamGia, btnDiemGiam, btnTachMon;

        // Chức năng
        private System.Windows.Forms.Button btnCongDon, btnChuyenBan, btnTachMonBottom, btnGiamGia2, btnGhiChu, btnThoat;

        // ✅ THÊM: Button đổi bàn
        private System.Windows.Forms.Button btnDoiBan;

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
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lvOrderList = new System.Windows.Forms.ListView();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblBan = new System.Windows.Forms.Label();
            this.lblTongTienLabel = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.lblGiamGiaLabel = new System.Windows.Forms.Label();
            this.lblGiamGia = new System.Windows.Forms.Label();
            this.lblThanhToanLabel = new System.Windows.Forms.Label();
            this.lblThanhToan = new System.Windows.Forms.Label();
            this.pnlCenter = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();

            // Initialize all buttons
            InitializeButtons();

            this.pnlLeft.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlCenter.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // Form
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlCenter);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlBottom);
            this.Name = "frmMain";
            this.Text = "Quản Lý Quán Ăn - POS System";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;

            // pnlLeft
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(240, 240, 255);
            this.pnlLeft.Controls.Add(this.lvOrderList);
            this.pnlLeft.Controls.Add(this.pnlTop);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Size = new System.Drawing.Size(400, 730);
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(5);

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(100, 100, 200);
            this.pnlTop.Controls.Add(this.lblDateTime);
            this.pnlTop.Controls.Add(this.lblBan);
            this.pnlTop.Controls.Add(this.lblTongTienLabel);
            this.pnlTop.Controls.Add(this.lblTongTien);
            this.pnlTop.Controls.Add(this.lblGiamGiaLabel);
            this.pnlTop.Controls.Add(this.lblGiamGia);
            this.pnlTop.Controls.Add(this.lblThanhToanLabel);
            this.pnlTop.Controls.Add(this.lblThanhToan);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 120;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(10);

            // Labels
            this.lblDateTime.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.lblDateTime.ForeColor = System.Drawing.Color.White;
            this.lblDateTime.Location = new System.Drawing.Point(10, 10);
            this.lblDateTime.Size = new System.Drawing.Size(200, 20);
            this.lblDateTime.Text = "01/01/2024 12:00:00";

            this.lblBan.AutoSize = true;
            this.lblBan.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.lblBan.Location = new System.Drawing.Point(20, 20);
            this.lblBan.Name = "lblBan";
            this.lblBan.Size = new System.Drawing.Size(100, 26);
            this.lblBan.TabIndex = 0;
            this.lblBan.Text = "Bàn 01";
            this.lblBan.Cursor = System.Windows.Forms.Cursors.Hand; // ✅ THÊM: Con trỏ tay
            this.lblBan.Click += new System.EventHandler(this.lblBan_Click); // ✅ THÊM: Event click

            this.lblTongTienLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblTongTienLabel.ForeColor = System.Drawing.Color.White;
            this.lblTongTienLabel.Location = new System.Drawing.Point(10, 45);
            this.lblTongTienLabel.Size = new System.Drawing.Size(100, 20);
            this.lblTongTienLabel.Text = "Tổng tiền:";

            this.lblTongTien.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.White;
            this.lblTongTien.Location = new System.Drawing.Point(150, 43);
            this.lblTongTien.Size = new System.Drawing.Size(220, 22);
            this.lblTongTien.Text = "0";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblGiamGiaLabel.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblGiamGiaLabel.ForeColor = System.Drawing.Color.White;
            this.lblGiamGiaLabel.Location = new System.Drawing.Point(10, 70);
            this.lblGiamGiaLabel.Size = new System.Drawing.Size(100, 20);
            this.lblGiamGiaLabel.Text = "Giảm giá:";

            this.lblGiamGia.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.lblGiamGia.ForeColor = System.Drawing.Color.LightGreen;
            this.lblGiamGia.Location = new System.Drawing.Point(150, 68);
            this.lblGiamGia.Size = new System.Drawing.Size(220, 20);
            this.lblGiamGia.Text = "0";
            this.lblGiamGia.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblThanhToanLabel.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.lblThanhToanLabel.ForeColor = System.Drawing.Color.White;
            this.lblThanhToanLabel.Location = new System.Drawing.Point(10, 95);
            this.lblThanhToanLabel.Size = new System.Drawing.Size(130, 20);
            this.lblThanhToanLabel.Text = "THANH TOÁN:";

            this.lblThanhToan.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblThanhToan.ForeColor = System.Drawing.Color.Yellow;
            this.lblThanhToan.Location = new System.Drawing.Point(150, 92);
            this.lblThanhToan.Size = new System.Drawing.Size(220, 25);
            this.lblThanhToan.Text = "0";
            this.lblThanhToan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lvOrderList
            this.lvOrderList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvOrderList.Font = new System.Drawing.Font("Arial", 10F);
            this.lvOrderList.Location = new System.Drawing.Point(5, 125);
            this.lvOrderList.BackColor = System.Drawing.Color.White;

            // pnlCenter
            this.pnlCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCenter.Size = new System.Drawing.Size(600, 730);
            this.pnlCenter.Padding = new System.Windows.Forms.Padding(5);
            SetupCenterPanel();

            // pnlRight
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Size = new System.Drawing.Size(400, 730);
            this.pnlRight.Padding = new System.Windows.Forms.Padding(5);
            SetupRightPanel();

            // pnlBottom
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Size = new System.Drawing.Size(1400, 70);
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(10);
            SetupBottomPanel();

            this.pnlLeft.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlCenter.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void InitializeButtons()
        {
            btnGoiCuon = new System.Windows.Forms.Button();
            btnNemRan = new System.Windows.Forms.Button();
            btnSaLach = new System.Windows.Forms.Button();
            btnGoiNgo = new System.Windows.Forms.Button();
            btnComChien = new System.Windows.Forms.Button();
            btnMi = new System.Windows.Forms.Button();
            btnPho = new System.Windows.Forms.Button();
            btnBanhMi = new System.Windows.Forms.Button();
            btnBanhNgot = new System.Windows.Forms.Button();
            btnKemDaBao = new System.Windows.Forms.Button();
            btnTraCaPhe = new System.Windows.Forms.Button();
            btnBanhBaoSuon = new System.Windows.Forms.Button();
            btnBia = new System.Windows.Forms.Button();
            btnNuocNgot = new System.Windows.Forms.Button();
            btn0 = new System.Windows.Forms.Button();
            btn1 = new System.Windows.Forms.Button();
            btn2 = new System.Windows.Forms.Button();
            btn3 = new System.Windows.Forms.Button();
            btn4 = new System.Windows.Forms.Button();
            btn5 = new System.Windows.Forms.Button();
            btn6 = new System.Windows.Forms.Button();
            btn7 = new System.Windows.Forms.Button();
            btn8 = new System.Windows.Forms.Button();
            btn9 = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            btnGiamGia = new System.Windows.Forms.Button();
            btnDiemGiam = new System.Windows.Forms.Button();
            btnTachMon = new System.Windows.Forms.Button();
            btnThanhToan = new System.Windows.Forms.Button();
            btnCongDon = new System.Windows.Forms.Button();
            btnChuyenBan = new System.Windows.Forms.Button();
            btnTachMonBottom = new System.Windows.Forms.Button();
            btnGiamGia2 = new System.Windows.Forms.Button();
            btnGhiChu = new System.Windows.Forms.Button();
            btnThoat = new System.Windows.Forms.Button();
            btnDoiBan = new System.Windows.Forms.Button();
        }

        private void SetupCenterPanel()
        {
            // Setup food buttons in center panel
            SetupFoodButton(btnGoiCuon, "Gỏi cuốn\n25,000đ", 10, 10, 145, 110, System.Drawing.Color.FromArgb(100, 180, 100));
            SetupFoodButton(btnNemRan, "Nem rán\n30,000đ", 165, 10, 145, 110, System.Drawing.Color.FromArgb(100, 180, 100));
            SetupFoodButton(btnSaLach, "Salad\n35,000đ", 320, 10, 145, 110, System.Drawing.Color.FromArgb(100, 180, 100));
            SetupFoodButton(btnGoiNgo, "Gỏi ngó sen\n40,000đ", 475, 10, 145, 110, System.Drawing.Color.FromArgb(100, 180, 100));

            SetupFoodButton(btnComChien, "Cơm chiên\n45,000đ", 10, 130, 145, 110, System.Drawing.Color.FromArgb(70, 130, 180));
            SetupFoodButton(btnMi, "Mì xào\n50,000đ", 165, 130, 145, 110, System.Drawing.Color.FromArgb(70, 130, 180));
            SetupFoodButton(btnPho, "Phở\n55,000đ", 320, 130, 145, 110, System.Drawing.Color.FromArgb(70, 130, 180));
            SetupFoodButton(btnBanhMi, "Bánh mì\n25,000đ", 475, 130, 145, 110, System.Drawing.Color.FromArgb(70, 130, 180));

            SetupFoodButton(btnBanhNgot, "Bánh ngọt\n30,000đ", 10, 250, 145, 110, System.Drawing.Color.FromArgb(255, 140, 100));
            SetupFoodButton(btnKemDaBao, "Kem đá bào\n35,000đ", 165, 250, 145, 110, System.Drawing.Color.FromArgb(255, 140, 100));
            SetupFoodButton(btnTraCaPhe, "Trà - Cà phê\n25,000đ", 320, 250, 145, 110, System.Drawing.Color.FromArgb(255, 140, 100));
            SetupFoodButton(btnBanhBaoSuon, "Bánh bao\n20,000đ", 475, 250, 145, 110, System.Drawing.Color.FromArgb(255, 140, 100));

            SetupFoodButton(btnBia, "Bia\n20,000đ", 10, 370, 145, 110, System.Drawing.Color.FromArgb(255, 140, 100));
            SetupFoodButton(btnNuocNgot, "Nước ngọt\n15,000đ", 165, 370, 145, 110, System.Drawing.Color.FromArgb(255, 140, 100));

            pnlCenter.Controls.AddRange(new System.Windows.Forms.Control[] {
                btnGoiCuon, btnNemRan, btnSaLach, btnGoiNgo,
                btnComChien, btnMi, btnPho, btnBanhMi,
                btnBanhNgot, btnKemDaBao, btnTraCaPhe, btnBanhBaoSuon,
                btnBia, btnNuocNgot
            });
        }

        private void SetupFoodButton(System.Windows.Forms.Button btn, string text, int x, int y, int w, int h, System.Drawing.Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            btn.Size = new System.Drawing.Size(w, h);
            btn.Location = new System.Drawing.Point(x, y);
            btn.Text = text;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.White;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            
            // ✅ Thêm event handler
            btn.Click += btnMonAn_Click;
        }

        private void SetupRightPanel()
        {
            int btnW = 125, btnH = 80, x = 10, y = 10, gap = 10;
            var purpleColor = System.Drawing.Color.FromArgb(120, 100, 200);
            var tableColor = System.Drawing.Color.FromArgb(70, 130, 180); // ✅ THÊM: Màu cho chọn bàn

            // ✅ THAY ĐỔI: Number buttons giờ là nút chọn bàn 1-9
            SetupTableButton(btn7, "Bàn 7", x, y, btnW, btnH, tableColor);
            SetupTableButton(btn8, "Bàn 8", x + btnW + gap, y, btnW, btnH, tableColor);
            SetupTableButton(btn9, "Bàn 9", x + (btnW + gap) * 2, y, btnW, btnH, tableColor);

            y += btnH + gap;
            SetupTableButton(btn4, "Bàn 4", x, y, btnW, btnH, tableColor);
            SetupTableButton(btn5, "Bàn 5", x + btnW + gap, y, btnW, btnH, tableColor);
            SetupTableButton(btn6, "Bàn 6", x + (btnW + gap) * 2, y, btnW, btnH, tableColor);

            y += btnH + gap;
            SetupTableButton(btn1, "Bàn 1", x, y, btnW, btnH, tableColor);
            SetupTableButton(btn2, "Bàn 2", x + btnW + gap, y, btnW, btnH, tableColor);
            SetupTableButton(btn3, "Bàn 3", x + (btnW + gap) * 2, y, btnW, btnH, tableColor);

            y += btnH + gap;
            // ✅ XÓA: Không dùng btn0 nữa
            SetupNumberButton(btnXoa, "Xóa", x, y, btnW, btnH, System.Drawing.Color.FromArgb(200, 50, 50));
            SetupNumberButton(btnGiamGia, "Giảm giá", x + btnW + gap, y, btnW * 2 + gap, btnH, System.Drawing.Color.FromArgb(255, 180, 50));

            y += btnH + gap + 20;
            // ✅ XÓA: btnDiemGiam - Không hiển thị nữa
            SetupNumberButton(btnTachMon, "Tách món", x, y, btnW * 3 + gap * 2, btnH, purpleColor);

            y += btnH + gap;
            SetupNumberButton(btnThanhToan, "Thanh toán VNĐ", x, y, btnW * 3 + gap * 2, btnH, System.Drawing.Color.FromArgb(255, 200, 50));
            btnThanhToan.ForeColor = System.Drawing.Color.Black;
            btnThanhToan.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);

            pnlRight.Controls.AddRange(new System.Windows.Forms.Control[] {
                btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9,
                btnXoa, btnGiamGia, btnTachMon, btnThanhToan
                // ✅ XÓA: btn0, btnDiemGiam không thêm vào
            });
        }

        // ✅ THÊM: Method mới cho button chọn bàn
        private void SetupTableButton(System.Windows.Forms.Button btn, string text, int x, int y, int w, int h, System.Drawing.Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            btn.Size = new System.Drawing.Size(w, h);
            btn.Location = new System.Drawing.Point(x, y);
            btn.Text = text;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            
            // ✅ Event handler cho chọn bàn
            btn.Click += btnChonBanNhanh_Click;
        }

        private void SetupNumberButton(System.Windows.Forms.Button btn, string text, int x, int y, int w, int h, System.Drawing.Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            btn.Size = new System.Drawing.Size(w, h);
            btn.Location = new System.Drawing.Point(x, y);
            btn.Text = text;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            
            // ✅ Thêm event handlers
            if (btn == btnXoa) btn.Click += btnXoa_Click;
            else if (btn == btnGiamGia) btn.Click += btnGiamGia_Click;
            else if (btn == btnTachMon) btn.Click += btnTachMon_Click;
            else if (btn == btnThanhToan) btn.Click += btnThanhToan_Click;
        }

        private void SetupBottomPanel()
        {
            int btnW = 130, btnH = 50, x = 10, gap = 10;
            var purpleColor = System.Drawing.Color.FromArgb(120, 100, 200);

            SetupBottomButton(btnCongDon, "Gộp đơn", x, 10, btnW, btnH, purpleColor);
            SetupBottomButton(btnChuyenBan, "Chuyển bàn", x + btnW + gap, 10, btnW, btnH, purpleColor);
            SetupBottomButton(btnTachMonBottom, "Tách món", x + (btnW + gap) * 2, 10, btnW, btnH, purpleColor);
            SetupBottomButton(btnGiamGia2, "Giảm giá", x + (btnW + gap) * 3, 10, btnW, btnH, purpleColor);
            
            // ✅ XÓA: btnGhiChu - Không hiển thị nữa
            
            // ✅ THÊM: Button đổi bàn
            btnDoiBan = new System.Windows.Forms.Button();
            SetupBottomButton(btnDoiBan, "🏠 Đổi bàn", x + (btnW + gap) * 4, 10, 130, btnH, System.Drawing.Color.FromArgb(70, 130, 180));
            btnDoiBan.Click += btnDoiBan_Click;
            
            SetupBottomButton(btnThoat, "✖ Thoát", x + (btnW + gap) * 4 + 140, 10, 120, btnH, System.Drawing.Color.FromArgb(220, 50, 50));

            pnlBottom.Controls.AddRange(new System.Windows.Forms.Control[] {
                btnCongDon, btnChuyenBan, btnTachMonBottom, btnGiamGia2, btnDoiBan, btnThoat
                // ✅ XÓA: btnGhiChu không thêm vào
            });
        }

        private void SetupBottomButton(System.Windows.Forms.Button btn, string text, int x, int y, int w, int h, System.Drawing.Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            btn.Size = new System.Drawing.Size(w, h);
            btn.Location = new System.Drawing.Point(x, y);
            btn.Text = text;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            
            // ✅ Thêm event handlers
            if (btn == btnCongDon) btn.Click += btnCongDon_Click;
            else if (btn == btnChuyenBan) btn.Click += btnChuyenBan_Click;
            else if (btn == btnTachMonBottom) btn.Click += btnTachMon_Click;
            else if (btn == btnGiamGia2) btn.Click += btnGiamGia_Click;
            else if (btn == btnThoat) btn.Click += btnThoat_Click;
            else if (btn == btnDoiBan) btn.Click += btnDoiBan_Click;
        }
    }
}
