using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.GUI
{
    public partial class FormBanHang : Form
    {
        private int maBanHienTai = 0;
        private int maHoaDonHienTai = 0;

        public FormBanHang()
        {
            InitializeComponent();
        }

        private void FormBanHang_Load(object sender, EventArgs e)
        {
            try
            {
                SetupDataGridView(); // Setup grid trước
                LoadBan();
                LoadDanhMuc();
                txtGiamGia.Text = "0";
                txtTongTien.Text = "0";
                txtThanhTien.Text = "0";
                lblBanDangChon.Text = ""; // Khởi tạo rỗng
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi tạo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridView()
        {
            // Clear columns cũ nếu có
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            
            // Tạo columns mới
            dataGridView1.Columns.Add("TenMonAn", "Món ăn");
            dataGridView1.Columns.Add("SoLuong", "SL");
            dataGridView1.Columns.Add("DonGia", "Đơn giá");
            dataGridView1.Columns.Add("ThanhTien", "Thành tiền");
            dataGridView1.Columns.Add("MaChiTiet", "Mã CT");
            dataGridView1.Columns.Add("MaMonAn", "Mã món");

            // Cấu hình columns
            dataGridView1.Columns["TenMonAn"].Width = 200;
            dataGridView1.Columns["TenMonAn"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns["SoLuong"].Width = 60;
            dataGridView1.Columns["DonGia"].Width = 100;
            dataGridView1.Columns["ThanhTien"].Width = 120;
            dataGridView1.Columns["MaChiTiet"].Visible = false;
            dataGridView1.Columns["MaMonAn"].Visible = false;

            // Format số
            dataGridView1.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dataGridView1.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dataGridView1.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridView1.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Cấu hình DataGridView
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridView1.RowHeadersVisible = true;
            dataGridView1.RowHeadersWidth = 40;
            
            // Màu sắc
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            dataGridView1.ColumnHeadersHeight = 35;
            dataGridView1.EnableHeadersVisualStyles = false;
        }

        private void LoadBan()
        {
            try
            {
                flowLayoutPanelBan.Controls.Clear();
                List<Ban> bans = BanBUS.Instance.GetAll();

                foreach (Ban ban in bans)
                {
                    Button btnBan = new Button();
                    btnBan.Size = new Size(120, 80);
                    btnBan.Text = ban.TenBan + "\n" + ban.TrangThai;
                    btnBan.Tag = ban.MaBan;
                    btnBan.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                    btnBan.Margin = new Padding(5);
                    btnBan.Click += BtnBan_Click;

                    // Đổi màu theo trạng thái
                    if (ban.TrangThai == "Trống")
                        btnBan.BackColor = Color.White; // Trắng = Trống
                    else if (ban.TrangThai == "Có khách")
                        btnBan.BackColor = Color.FromArgb(144, 238, 144); // Xanh lá nhạt = Có khách
                    else if (ban.TrangThai == "Đã đặt")
                        btnBan.BackColor = Color.LightYellow; // Vàng = Đã đặt
                    else
                        btnBan.BackColor = Color.LightGray; // Xám = Không xác định

                    // Thêm viền cho button
                    btnBan.FlatStyle = FlatStyle.Flat;
                    btnBan.FlatAppearance.BorderColor = Color.Gray;
                    btnBan.FlatAppearance.BorderSize = 1;

                    flowLayoutPanelBan.Controls.Add(btnBan);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải bàn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn != null)
                {
                    maBanHienTai = (int)btn.Tag;
                    
                    // Lấy tên bàn từ button text (lấy dòng đầu tiên)
                    string tenBan = btn.Text.Split('\n')[0];
                    
                    // Hiển thị bàn đang chọn
                    lblBanDangChon.Text = $"[{tenBan}]";

                    // CHỈ lấy hóa đơn nếu đã tồn tại, KHÔNG tạo mới
                    HoaDon hoaDon = HoaDonBUS.Instance.GetUnpaidByTable(maBanHienTai);
                    
                    if (hoaDon != null)
                    {
                        // Bàn đã có hóa đơn -> load chi tiết
                        maHoaDonHienTai = hoaDon.MaHoaDon;
                        LoadChiTietHoaDon();
                    }
                    else
                    {
                        // Bàn chưa có hóa đơn -> reset chi tiết
                        maHoaDonHienTai = 0;
                        dataGridView1.Rows.Clear();
                        txtTongTien.Text = "0";
                        txtGiamGia.Text = "0";
                        txtThanhTien.Text = "0";
                    }
                    
                    // KHÔNG gọi LoadBan() ở đây để tránh refresh không cần thiết
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhMuc()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                List<DanhMuc> danhMucs = DanhMucBUS.Instance.GetAll();

                foreach (DanhMuc dm in danhMucs)
                {
                    Button btnDanhMuc = new Button();
                    btnDanhMuc.Size = new Size(100, 50);
                    btnDanhMuc.Text = dm.TenDanhMuc;
                    btnDanhMuc.Tag = dm.MaDanhMuc;
                    btnDanhMuc.Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold);
                    btnDanhMuc.Margin = new Padding(5);
                    btnDanhMuc.Click += BtnDanhMuc_Click;
                    
                    if (!string.IsNullOrEmpty(dm.MauSac))
                        btnDanhMuc.BackColor = ColorTranslator.FromHtml(dm.MauSac);

                    flowLayoutPanel1.Controls.Add(btnDanhMuc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDanhMuc_Click(object sender, EventArgs e)
        {
            try
            {
                // *** SỬA: Kiểm tra maBanHienTai thay vì maHoaDonHienTai ***

                if (maBanHienTai == 0)
                {
                    MessageBox.Show("Vui lòng chọn bàn trước!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Button btn = sender as Button;
                if (btn != null)
                {
                    int maDanhMuc = (int)btn.Tag;
                    ShowMonAnMenu(maDanhMuc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowMonAnMenu(int maDanhMuc)
        {
            try
            {
                List<MonAn> monAns = MonAnBUS.Instance.GetMonAnByDanhMuc(maDanhMuc);

                if (monAns.Count == 0)
                {
                    MessageBox.Show("Danh mục này chưa có món ăn!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Tạo form popup để chọn món
                Form formMenu = new Form();
                formMenu.Text = "Chọn món ăn";
                formMenu.Size = new Size(650, 700);
                formMenu.StartPosition = FormStartPosition.CenterParent;
                formMenu.BackColor = Color.WhiteSmoke;

                FlowLayoutPanel flpMon = new FlowLayoutPanel();
                flpMon.Dock = DockStyle.Fill;
                flpMon.AutoScroll = true;
                flpMon.Padding = new Padding(10);
                formMenu.Controls.Add(flpMon);

                foreach (MonAn mon in monAns)
                {
                    Button btnMon = new Button();
                    btnMon.Size = new Size(180, 200); // Tăng size để hiển thị hình đẹp hơn
                    btnMon.Tag = mon;
                    btnMon.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    btnMon.Margin = new Padding(8);
                    btnMon.FlatStyle = FlatStyle.Flat;
                    btnMon.FlatAppearance.BorderSize = 2;
                    btnMon.FlatAppearance.BorderColor = Color.DarkGray;
                    btnMon.Cursor = Cursors.Hand;
                    btnMon.TextAlign = ContentAlignment.BottomCenter;
                    btnMon.Padding = new Padding(5, 5, 5, 10);
                    
                    // ✅ HIỂN THỊ HÌNH ẢNH MÓN ĂN
                    if (!string.IsNullOrEmpty(mon.HinhAnh))
                    {
                        string imagePath = mon.HinhAnh;
                        
                        // Chuyển sang đường dẫn tuyệt đối nếu là đường dẫn tương đối
                        if (!System.IO.Path.IsPathRooted(imagePath))
                        {
                            imagePath = System.IO.Path.Combine(Application.StartupPath, imagePath);
                        }
                        
                        if (System.IO.File.Exists(imagePath))
                        {
                            try
                            {
                                // Load hình ảnh
                                Image img = Image.FromFile(imagePath);
                                
                                // Set làm background
                                btnMon.BackgroundImage = img;
                                btnMon.BackgroundImageLayout = ImageLayout.Zoom;
                                
                                // Text màu trắng để dễ đọc trên hình
                                btnMon.ForeColor = Color.White;
                                btnMon.Text = $"  {mon.TenMonAn}  \n  {mon.DonGia:N0} VNĐ  ";
                            }
                            catch (Exception ex)
                            {
                                // Lỗi load hình → dùng màu nền
                                btnMon.BackColor = Color.FromArgb(52, 152, 219);
                                btnMon.ForeColor = Color.White;
                                btnMon.Text = $"{mon.TenMonAn}\n{mon.DonGia:N0} VNĐ\n(Lỗi load hình)";
                            }
                        }
                        else
                        {
                            // File không tồn tại → dùng màu nền
                            btnMon.BackColor = Color.FromArgb(52, 152, 219);
                            btnMon.ForeColor = Color.White;
                            btnMon.Text = $"{mon.TenMonAn}\n{mon.DonGia:N0} VNĐ";
                        }
                    }
                    else
                    {
                        // Không có đường dẫn hình → dùng màu nền
                        btnMon.BackColor = Color.FromArgb(52, 152, 219);
                        btnMon.ForeColor = Color.White;
                        btnMon.Text = $"{mon.TenMonAn}\n{mon.DonGia:N0} VNĐ";
                    }
                    
                    // Hover effect
                    btnMon.MouseEnter += (s, e) =>
                    {
                        btnMon.FlatAppearance.BorderColor = Color.FromArgb(46, 204, 113);
                        btnMon.FlatAppearance.BorderSize = 3;
                    };
                    
                    btnMon.MouseLeave += (s, e) =>
                    {
                        btnMon.FlatAppearance.BorderColor = Color.DarkGray;
                        btnMon.FlatAppearance.BorderSize = 2;
                    };
                    
                    btnMon.Click += (s, e) =>
                    {
                        ThemMonVaoHoaDon(mon);
                        formMenu.Close();
                    };

                    flpMon.Controls.Add(btnMon);
                }

                // Giải phóng bộ nhớ khi đóng form
                formMenu.FormClosing += (s, e) =>
                {
                    foreach (Control c in flpMon.Controls)
                    {
                        if (c is Button btn && btn.BackgroundImage != null)
                        {
                            btn.BackgroundImage.Dispose();
                            btn.BackgroundImage = null;
                        }
                    }
                };

                formMenu.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ThemMonVaoHoaDon(MonAn mon)
        {
            try
            {
                if (maBanHienTai == 0)
                {
                    MessageBox.Show("Vui lòng chọn bàn trước!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hỏi số lượng
                using (Form formSoLuong = new Form())
                {
                    formSoLuong.Text = "Số lượng";
                    formSoLuong.Size = new Size(300, 150);
                    formSoLuong.StartPosition = FormStartPosition.CenterParent;
                    formSoLuong.FormBorderStyle = FormBorderStyle.FixedDialog;
                    formSoLuong.MaximizeBox = false;
                    formSoLuong.MinimizeBox = false;

                    Label lblMon = new Label();
                    lblMon.Text = $"Nhập số lượng cho món '{mon.TenMonAn}':";
                    lblMon.Location = new Point(10, 10);
                    lblMon.Size = new Size(270, 30);
                    formSoLuong.Controls.Add(lblMon);

                    TextBox txtSoLuong = new TextBox();
                    txtSoLuong.Text = "1";
                    txtSoLuong.Location = new Point(10, 45);
                    txtSoLuong.Size = new Size(260, 25);
                    formSoLuong.Controls.Add(txtSoLuong);

                    Button btnOK = new Button();
                    btnOK.Text = "OK";
                    btnOK.DialogResult = DialogResult.OK;
                    btnOK.Location = new Point(100, 80);
                    btnOK.Size = new Size(75, 30);
                    formSoLuong.Controls.Add(btnOK);

                    Button btnCancel = new Button();
                    btnCancel.Text = "Hủy";
                    btnCancel.DialogResult = DialogResult.Cancel;
                    btnCancel.Location = new Point(180, 80);
                    btnCancel.Size = new Size(75, 30);
                    formSoLuong.Controls.Add(btnCancel);

                    formSoLuong.AcceptButton = btnOK;
                    formSoLuong.CancelButton = btnCancel;

                    if (formSoLuong.ShowDialog() == DialogResult.OK)
                    {
                        int soLuong = 0;
                        if (!int.TryParse(txtSoLuong.Text, out soLuong) || soLuong <= 0)
                        {
                            MessageBox.Show("Số lượng không hợp lệ!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // *** QUAN TRỌNG: Tạo hóa đơn mới nếu chưa có ***
                        if (maHoaDonHienTai == 0)
                        {
                            maHoaDonHienTai = HoaDonBUS.Instance.TaoHoaDonMoi(maBanHienTai);
                            if (maHoaDonHienTai == 0)
                            {
                                MessageBox.Show("Không thể tạo hóa đơn!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // Thêm món vào hóa đơn
                        if (HoaDonBUS.Instance.ThemMonVaoHoaDon(maHoaDonHienTai, mon.MaMonAn, soLuong))
                        {
                            LoadChiTietHoaDon();
                            TinhTongTien();
                            
                            // Refresh trạng thái bàn (chuyển sang màu xanh)
                            LoadBan();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChiTietHoaDon()
        {
            try
            {
                if (maHoaDonHienTai == 0)
                    return;

                dataGridView1.Rows.Clear();
                List<ChiTietHoaDon> chiTiets = HoaDonBUS.Instance.GetChiTietHoaDon(maHoaDonHienTai);

                foreach (ChiTietHoaDon ct in chiTiets)
                {
                    dataGridView1.Rows.Add(
                        ct.TenMonAn,
                        ct.SoLuong,
                        ct.DonGia,
                        ct.ThanhTien,
                        ct.MaChiTiet,
                        ct.MaMonAn
                    );
                }

                TinhTongTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TinhTongTien()
        {
            try
            {
                decimal tongTien = 0;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["ThanhTien"].Value != null)
                    {
                        tongTien += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                    }
                }

                txtTongTien.Text = tongTien.ToString("N0");

                // Tính thành tiền sau giảm giá
                decimal giamGia = 0;
                if (decimal.TryParse(txtGiamGia.Text.Replace(",", ""), out giamGia))
                {
                    decimal thanhTien = tongTien - giamGia;
                    if (thanhTien < 0) thanhTien = 0;
                    txtThanhTien.Text = thanhTien.ToString("N0");
                }
                else
                {
                    txtThanhTien.Text = tongTien.ToString("N0");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tính tổng tiền: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc muốn xóa món này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int maChiTiet = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MaChiTiet"].Value);
                    
                    if (HoaDonBUS.Instance.XoaMonKhoiHoaDon(maChiTiet))
                    {
                        LoadChiTietHoaDon();
                        
                        // *** KIỂM TRA VÀ XÓA HÓA ĐƠN RỖNG ***
                        if (dataGridView1.Rows.Count == 0 && maHoaDonHienTai > 0 && maBanHienTai > 0)
                        {
                            try
                            {
                                // Xóa hóa đơn rỗng
                                bool xoaHoaDonThanhCong = HoaDonBUS.Instance.XoaHoaDon(maHoaDonHienTai);
                                
                                // Dù xóa hóa đơn có thành công hay không, vẫn cập nhật trạng thái bàn
                                BanBUS.Instance.UpdateStatus(maBanHienTai, "Trống", null);
                                
                                // Reset biến
                                int maBanTemp = maBanHienTai; // Lưu lại để debug
                                maHoaDonHienTai = 0;
                                maBanHienTai = 0;
                                lblBanDangChon.Text = "";
                                txtTongTien.Text = "0";
                                txtGiamGia.Text = "0";
                                txtThanhTien.Text = "0";
                                
                                // Refresh UI
                                LoadBan();
                                
                                MessageBox.Show(
                                    $"Đã xóa món cuối cùng!\n" +
                                    $"Bàn {maBanTemp} đã trở về trạng thái trống.\n" +
                                    $"(Hóa đơn: {(xoaHoaDonThanhCong ? "Đã xóa" : "Lỗi nhưng đã cập nhật bàn")})", 
                                    "Thông báo",
                                    MessageBoxButtons.OK, 
                                    MessageBoxIcon.Information);
                            }
                            catch (Exception exDelete)
                            {
                                // Nếu xóa hóa đơn lỗi, vẫn cập nhật trạng thái bàn
                                try
                                {
                                    BanBUS.Instance.UpdateStatus(maBanHienTai, "Trống", null);
                                    
                                    // Reset
                                    maHoaDonHienTai = 0;
                                    maBanHienTai = 0;
                                    lblBanDangChon.Text = "";
                                    txtTongTien.Text = "0";
                                    txtGiamGia.Text = "0";
                                    txtThanhTien.Text = "0";
                                    
                                    LoadBan();
                                    
                                    MessageBox.Show(
                                        $"Đã xóa món cuối cùng và cập nhật bàn về trống.\n" +
                                        $"(Lỗi khi xóa hóa đơn: {exDelete.Message})", 
                                        "Thông báo",
                                        MessageBoxButtons.OK, 
                                        MessageBoxIcon.Warning);
                                }
                                catch (Exception exUpdate)
                                {
                                    MessageBox.Show(
                                        $"Lỗi khi cập nhật trạng thái bàn: {exUpdate.Message}\n" +
                                        $"Vui lòng refresh lại (F5)", 
                                        "Lỗi",
                                        MessageBoxButtons.OK, 
                                        MessageBoxIcon.Error);
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Xóa món thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa món: " + ex.Message + "\n\nStack: " + ex.StackTrace, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                if (maHoaDonHienTai == 0)
                {
                    MessageBox.Show("Không có hóa đơn nào để thanh toán!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("Hóa đơn chưa có món nào!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hỏi phương thức thanh toán
                using (Form formThanhToan = new Form())
                {
                    formThanhToan.Text = "Thanh toán";
                    formThanhToan.Size = new Size(350, 250);
                    formThanhToan.StartPosition = FormStartPosition.CenterParent;
                    formThanhToan.FormBorderStyle = FormBorderStyle.FixedDialog;
                    formThanhToan.MaximizeBox = false;
                    formThanhToan.MinimizeBox = false;

                    Label lblTongTienTT = new Label();
                    lblTongTienTT.Text = $"Tổng tiền: {txtTongTien.Text} VNĐ";
                    lblTongTienTT.Location = new Point(20, 20);
                    lblTongTienTT.Size = new Size(300, 25);
                    lblTongTienTT.Font = new Font("Microsoft Sans Serif", 11);
                    formThanhToan.Controls.Add(lblTongTienTT);

                    Label lblGiamGiaTT = new Label();
                    lblGiamGiaTT.Text = $"Giảm giá: {txtGiamGia.Text} VNĐ";
                    lblGiamGiaTT.Location = new Point(20, 50);
                    lblGiamGiaTT.Size = new Size(300, 25);
                    lblGiamGiaTT.Font = new Font("Microsoft Sans Serif", 11);
                    formThanhToan.Controls.Add(lblGiamGiaTT);

                    Label lblThanhTienTT = new Label();
                    lblThanhTienTT.Text = $"Thành tiền: {txtThanhTien.Text} VNĐ";
                    lblThanhTienTT.Location = new Point(20, 80);
                    lblThanhTienTT.Size = new Size(300, 30);
                    lblThanhTienTT.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Bold);
                    lblThanhTienTT.ForeColor = Color.Red;
                    formThanhToan.Controls.Add(lblThanhTienTT);

                    Label lblPhuongThuc = new Label();
                    lblPhuongThuc.Text = "Phương thức thanh toán:";
                    lblPhuongThuc.Location = new Point(20, 120);
                    lblPhuongThuc.Size = new Size(200, 25);
                    formThanhToan.Controls.Add(lblPhuongThuc);

                    ComboBox cboPhuongThuc = new ComboBox();
                    cboPhuongThuc.Items.AddRange(new string[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
                    cboPhuongThuc.SelectedIndex = 0;
                    cboPhuongThuc.Location = new Point(20, 145);
                    cboPhuongThuc.Size = new Size(200, 25);
                    cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
                    formThanhToan.Controls.Add(cboPhuongThuc);

                    Button btnXacNhan = new Button();
                    btnXacNhan.Text = "Xác nhận";
                    btnXacNhan.BackColor = Color.FromArgb(46, 204, 113);
                    btnXacNhan.ForeColor = Color.White;
                    btnXacNhan.FlatStyle = FlatStyle.Flat;
                    btnXacNhan.DialogResult = DialogResult.OK;
                    btnXacNhan.Location = new Point(20, 180);
                    btnXacNhan.Size = new Size(100, 35);
                    formThanhToan.Controls.Add(btnXacNhan);

                    Button btnHuy = new Button();
                    btnHuy.Text = "Hủy";
                    btnHuy.DialogResult = DialogResult.Cancel;
                    btnHuy.Location = new Point(130, 180);
                    btnHuy.Size = new Size(100, 35);
                    formThanhToan.Controls.Add(btnHuy);

                    formThanhToan.AcceptButton = btnXacNhan;
                    formThanhToan.CancelButton = btnHuy;

                    if (formThanhToan.ShowDialog() == DialogResult.OK)
                    {
                        decimal giamGia = 0;
                        decimal.TryParse(txtGiamGia.Text.Replace(",", ""), out giamGia);

                        string phuongThuc = cboPhuongThuc.SelectedItem.ToString();

                        if (HoaDonBUS.Instance.ThanhToanHoaDon(maHoaDonHienTai, giamGia, phuongThuc))
                        {
                            MessageBox.Show(
                                $"Thanh toán thành công!\n" +
                                $"Tổng tiền: {txtTongTien.Text} VNĐ\n" +
                                $"Giảm giá: {txtGiamGia.Text} VNĐ\n" +
                                $"Thành tiền: {txtThanhTien.Text} VNĐ\n" +
                                $"Phương thức: {phuongThuc}",
                                "Thành công",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            // Reset
                            maHoaDonHienTai = 0;
                            maBanHienTai = 0;
                            dataGridView1.Rows.Clear();
                            txtTongTien.Text = "0";
                            txtGiamGia.Text = "0";
                            txtThanhTien.Text = "0";
                            lblBanDangChon.Text = ""; // Xóa tên bàn
                            LoadBan(); // Refresh trạng thái bàn
                        }
                        else
                        {
                            MessageBox.Show("Thanh toán thất bại!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
