using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.GUI
{
    public partial class FormQLBAN : Form
    {
        public FormQLBAN()
        {
            InitializeComponent();
        }

        private void FormQLBAN_Load(object sender, EventArgs e)
        {
            try
            {
                // *** Enable textbox Mã bàn ***
                txtMaBan.Enabled = true;
                txtMaBan.ReadOnly = false;
                
                LoadTrangThai();
                LoadBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Trống");
            cboTrangThai.Items.Add("Có khách");
            cboTrangThai.Items.Add("Đã đặt");
            cboTrangThai.SelectedIndex = 0;
        }

        private void LoadBan()
        {
            try
            {
                List<Ban> bans = BanBUS.Instance.GetAll();

                dgvBan.DataSource = null;
                dgvBan.DataSource = bans;

                // Đặt tên cột
                dgvBan.Columns["MaBan"].HeaderText = "Mã bàn";
                dgvBan.Columns["TenBan"].HeaderText = "Tên bàn";
                dgvBan.Columns["SoChoNgoi"].HeaderText = "Số chỗ ngồi";
                dgvBan.Columns["TrangThai"].HeaderText = "Trạng thái";
                dgvBan.Columns["ViTri"].HeaderText = "Vị trí";
                dgvBan.Columns["GioVao"].HeaderText = "Giờ vào";

                // Đặt độ rộng cột
                dgvBan.Columns["MaBan"].Width = 80;
                dgvBan.Columns["TenBan"].Width = 120;
                dgvBan.Columns["SoChoNgoi"].Width = 100;
                dgvBan.Columns["TrangThai"].Width = 120;
                dgvBan.Columns["ViTri"].Width = 150;
                dgvBan.Columns["GioVao"].Width = 150;

                // Format giờ vào
                dgvBan.Columns["GioVao"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách bàn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvBan_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBan.CurrentRow != null && dgvBan.CurrentRow.DataBoundItem != null)
            {
                Ban ban = dgvBan.CurrentRow.DataBoundItem as Ban;
                if (ban != null)
                {
                    // Bỏ dòng: txtMaBan.Enabled = false; - Cho phép sửa mã
                    txtMaBan.Text = ban.MaBan.ToString();
                    txtTenBan.Text = ban.TenBan;
                    txtSoChoNgoi.Text = ban.SoChoNgoi.ToString();
                    txtViTri.Text = ban.ViTri;
                    
                    // Fix: Normalize trạng thái để match với ComboBox
                    string trangThai = ban.TrangThai?.Trim() ?? "Trống";
                    
                    // So sánh và set ComboBox
                    if (trangThai == "Trống" || trangThai.Contains("Tr"))
                        cboTrangThai.SelectedIndex = 0; // Trống
                    else if (trangThai == "Có khách" || trangThai.Contains("khách"))
                        cboTrangThai.SelectedIndex = 1; // Có khách
                    else if (trangThai == "Đã đặt" || trangThai.Contains("đặt"))
                        cboTrangThai.SelectedIndex = 2; // Đã đặt
                    else
                        cboTrangThai.SelectedIndex = 0; // Default: Trống
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(txtTenBan.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên bàn!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenBan.Focus();
                    return;
                }

                int soChoNgoi = 0;
                if (!int.TryParse(txtSoChoNgoi.Text, out soChoNgoi) || soChoNgoi <= 0)
                {
                    MessageBox.Show("Số chỗ ngồi không hợp lệ!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoChoNgoi.Focus();
                    return;
                }

                // Tạo bàn mới
                Ban ban = new Ban
                {
                    TenBan = txtTenBan.Text.Trim(),
                    SoChoNgoi = soChoNgoi,
                    TrangThai = cboTrangThai.SelectedItem.ToString(),
                    ViTri = txtViTri.Text.Trim()
                };

                // Thêm vào database
                if (BanBUS.Instance.Insert(ban))
                {
                    MessageBox.Show("Thêm bàn thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBan();
                }
                else
                {
                    MessageBox.Show("Thêm bàn thất bại!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(txtMaBan.Text))
                {
                    MessageBox.Show("Vui lòng chọn bàn cần sửa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTenBan.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên bàn!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenBan.Focus();
                    return;
                }

                int soChoNgoi = 0;
                if (!int.TryParse(txtSoChoNgoi.Text, out soChoNgoi) || soChoNgoi <= 0)
                {
                    MessageBox.Show("Số chỗ ngồi không hợp lệ!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoChoNgoi.Focus();
                    return;
                }

                // Validate ComboBox
                if (cboTrangThai.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn trạng thái!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác nhận
                DialogResult result = MessageBox.Show("Bạn có chắc muốn cập nhật bàn này?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Lấy trạng thái từ ComboBox và normalize
                    string trangThai = cboTrangThai.SelectedItem.ToString().Trim();
                    
                    // Map sang giá trị chuẩn
                    if (trangThai.Contains("Tr") || trangThai.Contains("tr"))
                        trangThai = "Trống";
                    else if (trangThai.Contains("khách"))
                        trangThai = "Có khách";
                    else if (trangThai.Contains("đặt"))
                        trangThai = "Đã đặt";
                    
                    // Tạo đối tượng bàn
                    Ban ban = new Ban
                    {
                        MaBan = int.Parse(txtMaBan.Text),
                        TenBan = txtTenBan.Text.Trim(),
                        SoChoNgoi = soChoNgoi,
                        TrangThai = trangThai, // Dùng giá trị đã normalize
                        ViTri = txtViTri.Text.Trim()
                    };

                    // Debug log
                    System.Diagnostics.Debug.WriteLine($"Updating Ban: MaBan={ban.MaBan}, TrangThai='{ban.TrangThai}'");

                    // Cập nhật
                    if (BanBUS.Instance.Update(ban))
                    {
                        MessageBox.Show("Cập nhật bàn thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBan();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật bàn thất bại!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message + "\n\nChi tiết: " + ex.StackTrace, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(txtMaBan.Text))
                {
                    MessageBox.Show("Vui lòng chọn bàn cần xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra trạng thái bàn
                if (cboTrangThai.SelectedItem.ToString() != "Trống")
                {
                    MessageBox.Show("Chỉ có thể xóa bàn đang trống!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác nhận
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc muốn xóa bàn '{txtTenBan.Text}'?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    int maBan = int.Parse(txtMaBan.Text);

                    // Xóa
                    if (BanBUS.Instance.Delete(maBan))
                    {
                        MessageBox.Show("Xóa bàn thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBan();
                    }
                    else
                    {
                        MessageBox.Show("Xóa bàn thất bại!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtMaBan.Clear();
            // Bỏ dòng: txtMaBan.Enabled = false; - Cho phép nhập mã
            txtTenBan.Clear();
            txtSoChoNgoi.Clear();
            txtViTri.Clear();
            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;
            txtTenBan.Focus();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                ClearInputs();
                LoadBan();
                MessageBox.Show("Đã làm mới dữ liệu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi làm mới: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
