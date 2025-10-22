using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.GUI
{
    public partial class FormQLMonAn : Form
    {
        private string selectedImagePath = "";

        public FormQLMonAn()
        {
            InitializeComponent();
        }

        private void FormQLMonAn_Load(object sender, EventArgs e)
        {
            try
            {
                // *** Enable textbox Mã món ăn ***
                txtMaMonAn.Enabled = true;
                txtMaMonAn.ReadOnly = false;
                
                LoadDanhMuc();
                LoadTrangThai();
                LoadMonAn();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhMuc()
        {
            try
            {
                List<DanhMuc> danhMucs = DanhMucBUS.Instance.GetAll();
                cboDanhMuc.DataSource = danhMucs;
                cboDanhMuc.DisplayMember = "TenDanhMuc";
                cboDanhMuc.ValueMember = "MaDanhMuc";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Còn");
            cboTrangThai.Items.Add("Hết");
            cboTrangThai.SelectedIndex = 0;
        }

        private void LoadMonAn()
        {
            try
            {
                List<MonAn> monAns = MonAnBUS.Instance.GetAllMonAn();
                
                dgvMonAn.DataSource = null;
                dgvMonAn.DataSource = monAns;

                // Đặt tên cột
                if (dgvMonAn.Columns.Count > 0)
                {
                    dgvMonAn.Columns["MaMonAn"].HeaderText = "Mã";
                    dgvMonAn.Columns["TenMonAn"].HeaderText = "Tên món ăn";
                    dgvMonAn.Columns["MaDanhMuc"].HeaderText = "Mã danh mục";
                    dgvMonAn.Columns["DonGia"].HeaderText = "Đơn giá";
                    dgvMonAn.Columns["TrangThai"].HeaderText = "Trạng thái";
                    dgvMonAn.Columns["MoTa"].HeaderText = "Mô tả";
                    dgvMonAn.Columns["HinhAnh"].HeaderText = "Hình ảnh";

                    // Format đơn giá
                    dgvMonAn.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                    dgvMonAn.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                    // Ẩn cột hình ảnh
                    dgvMonAn.Columns["HinhAnh"].Visible = false;

                    // Đặt độ rộng cột
                    dgvMonAn.Columns["MaMonAn"].Width = 60;
                    dgvMonAn.Columns["TenMonAn"].Width = 200;
                    dgvMonAn.Columns["MaDanhMuc"].Width = 80;
                    dgvMonAn.Columns["DonGia"].Width = 100;
                    dgvMonAn.Columns["TrangThai"].Width = 100;
                }

                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách món ăn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMonAn_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMonAn.CurrentRow != null && dgvMonAn.CurrentRow.DataBoundItem != null)
            {
                MonAn monAn = dgvMonAn.CurrentRow.DataBoundItem as MonAn;
                if (monAn != null)
                {
                    // Bỏ dòng: txtMaMonAn.Enabled = false; - Cho phép sửa mã
                    txtMaMonAn.Text = monAn.MaMonAn.ToString();
                    txtTenMonAn.Text = monAn.TenMonAn;
                    cboDanhMuc.SelectedValue = monAn.MaDanhMuc;
                    txtDonGia.Text = monAn.DonGia.ToString("N0");
                    txtMoTa.Text = monAn.MoTa;
                    cboTrangThai.SelectedItem = monAn.TrangThai ?? "Còn";

                    // Hiển thị hình ảnh
                    if (!string.IsNullOrEmpty(monAn.HinhAnh) && File.Exists(monAn.HinhAnh))
                    {
                        try
                        {
                            picHinhAnh.Image = Image.FromFile(monAn.HinhAnh);
                            selectedImagePath = monAn.HinhAnh;
                        }
                        catch
                        {
                            picHinhAnh.Image = null;
                            selectedImagePath = "";
                        }
                    }
                    else
                    {
                        picHinhAnh.Image = null;
                        selectedImagePath = "";
                    }
                }
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Title = "Chọn hình ảnh món ăn";
                    openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                    openFileDialog.InitialDirectory = Application.StartupPath;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Hiển thị ảnh đã chọn
                        picHinhAnh.Image = Image.FromFile(openFileDialog.FileName);
                        selectedImagePath = openFileDialog.FileName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn ảnh: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(txtTenMonAn.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên món ăn!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenMonAn.Focus();
                    return;
                }

                if (cboDanhMuc.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn danh mục!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboDanhMuc.Focus();
                    return;
                }

                decimal donGia = 0;
                if (!decimal.TryParse(txtDonGia.Text.Replace(",", ""), out donGia) || donGia < 0)
                {
                    MessageBox.Show("Đơn giá không hợp lệ!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDonGia.Focus();
                    return;
                }

                // Tạo món ăn mới
                MonAn monAn = new MonAn
                {
                    TenMonAn = txtTenMonAn.Text.Trim(),
                    MaDanhMuc = (int)cboDanhMuc.SelectedValue,
                    DonGia = donGia,
                    MoTa = txtMoTa.Text.Trim(),
                    TrangThai = cboTrangThai.SelectedItem.ToString(),
                    HinhAnh = selectedImagePath
                };

                // Thêm vào database
                if (MonAnBUS.Instance.ThemMonAn(monAn))
                {
                    MessageBox.Show("Thêm món ăn thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMonAn();
                }
                else
                {
                    MessageBox.Show("Thêm món ăn thất bại!", "Lỗi",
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
                if (string.IsNullOrWhiteSpace(txtMaMonAn.Text))
                {
                    MessageBox.Show("Vui lòng chọn món ăn cần sửa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTenMonAn.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên món ăn!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenMonAn.Focus();
                    return;
                }

                if (cboDanhMuc.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn danh mục!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboDanhMuc.Focus();
                    return;
                }

                decimal donGia = 0;
                if (!decimal.TryParse(txtDonGia.Text.Replace(",", ""), out donGia) || donGia < 0)
                {
                    MessageBox.Show("Đơn giá không hợp lệ!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDonGia.Focus();
                    return;
                }

                // Xác nhận
                DialogResult result = MessageBox.Show("Bạn có chắc muốn cập nhật món ăn này?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Tạo đối tượng món ăn
                    MonAn monAn = new MonAn
                    {
                        MaMonAn = int.Parse(txtMaMonAn.Text),
                        TenMonAn = txtTenMonAn.Text.Trim(),
                        MaDanhMuc = (int)cboDanhMuc.SelectedValue,
                        DonGia = donGia,
                        MoTa = txtMoTa.Text.Trim(),
                        TrangThai = cboTrangThai.SelectedItem.ToString(),
                        HinhAnh = selectedImagePath
                    };

                    // Cập nhật
                    if (MonAnBUS.Instance.UpdateMonAn(monAn))
                    {
                        MessageBox.Show("Cập nhật món ăn thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMonAn();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật món ăn thất bại!", "Lỗi",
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

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(txtMaMonAn.Text))
                {
                    MessageBox.Show("Vui lòng chọn món ăn cần xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác nhận
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc muốn xóa món ăn '{txtTenMonAn.Text}'?\n" +
                    "Lưu ý: Món ăn đã có trong hóa đơn sẽ không thể xóa!",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    int maMonAn = int.Parse(txtMaMonAn.Text);

                    // Xóa
                    if (MonAnBUS.Instance.XoaMonAn(maMonAn))
                    {
                        MessageBox.Show("Xóa món ăn thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMonAn();
                    }
                    else
                    {
                        MessageBox.Show("Xóa món ăn thất bại!", "Lỗi",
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

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TimKiem();
                e.SuppressKeyPress = true;
            }
        }

        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    LoadMonAn();
                    return;
                }

                List<MonAn> monAns = MonAnBUS.Instance.SearchMonAn(keyword);
                dgvMonAn.DataSource = null;
                dgvMonAn.DataSource = monAns;

                if (monAns.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy món ăn nào!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtMaMonAn.Clear();
            // Bỏ dòng: txtMaMonAn.Enabled = false; - Cho phép nhập mã
            txtTenMonAn.Clear();
            txtDonGia.Clear();
            txtMoTa.Clear();
            picHinhAnh.Image = null;
            selectedImagePath = "";
            
            if (cboDanhMuc.Items.Count > 0)
                cboDanhMuc.SelectedIndex = 0;
            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;
            
            txtTenMonAn.Focus();
        }

        private void btnaddDanhMuc_Click(object sender, EventArgs e)
        {
            try
            {
                FormQLDanhMuc formDanhMuc = new FormQLDanhMuc();
                formDanhMuc.ShowDialog();
                
                // Reload danh mục sau khi đóng form
                LoadDanhMuc();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form quản lý danh mục: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                ClearInputs();
                LoadMonAn();
                LoadDanhMuc();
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
