using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.GUI
{
    public partial class FormQLDanhMuc : Form
    {
        public FormQLDanhMuc()
        {
            InitializeComponent();
        }

        private void FormQLDanhMuc_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDanhMuc();
                ClearInputs();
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
                
                // Tạo DataTable với thông tin đầy đủ
                System.Data.DataTable dt = new System.Data.DataTable();
                dt.Columns.Add("MaDanhMuc", typeof(int));
                dt.Columns.Add("TenDanhMuc", typeof(string));
                dt.Columns.Add("SoLuongMon", typeof(int));

                foreach (var dm in danhMucs)
                {
                    // Đếm số lượng món ăn theo danh mục
                    int soLuongMon = MonAnBUS.Instance.GetMonAnByDanhMuc(dm.MaDanhMuc).Count;
                    dt.Rows.Add(dm.MaDanhMuc, dm.TenDanhMuc, soLuongMon);
                }

                dgvDanhMuc.DataSource = dt;

                // Đặt tên cột
                if (dgvDanhMuc.Columns.Count > 0)
                {
                    dgvDanhMuc.Columns["MaDanhMuc"].HeaderText = "Mã Danh Mục";
                    dgvDanhMuc.Columns["TenDanhMuc"].HeaderText = "Tên Danh Mục";
                    dgvDanhMuc.Columns["SoLuongMon"].HeaderText = "Số Lượng Món";

                    // Đặt độ rộng cột
                    dgvDanhMuc.Columns["MaDanhMuc"].Width = 120;
                    dgvDanhMuc.Columns["TenDanhMuc"].Width = 300;
                    dgvDanhMuc.Columns["SoLuongMon"].Width = 120;

                    // Căn giữa cột Mã và Số lượng
                    dgvDanhMuc.Columns["MaDanhMuc"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDanhMuc.Columns["SoLuongMon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // Ẩn cột MauSac nếu có
                    if (dgvDanhMuc.Columns.Contains("MauSac"))
                        dgvDanhMuc.Columns["MauSac"].Visible = false;
                }

                // Hiển thị tổng số
                lblTongSo.Text = $"Tổng số: {danhMucs.Count} danh mục";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh mục: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDanhMuc_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhMuc.CurrentRow != null && dgvDanhMuc.CurrentRow.Index >= 0)
            {
                try
                {
                    // Lấy dữ liệu từ DataGridView
                    int maDanhMuc = Convert.ToInt32(dgvDanhMuc.CurrentRow.Cells["MaDanhMuc"].Value);
                    string tenDanhMuc = dgvDanhMuc.CurrentRow.Cells["TenDanhMuc"].Value?.ToString() ?? "";

                    txtMaDanhMuc.Text = maDanhMuc.ToString();
                    txtTenDanhMuc.Text = tenDanhMuc;
                    
                    // KHÔNG disable mã - cho phép edit
                    txtMaDanhMuc.Enabled = true;
                }
                catch (Exception ex)
                {
                    // Ignore lỗi khi chuyển đổi dữ liệu
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(txtTenDanhMuc.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên danh mục!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDanhMuc.Focus();
                    return;
                }

                // Kiểm tra trùng tên
                List<DanhMuc> existing = DanhMucBUS.Instance.GetAll();
                if (existing.Exists(dm => dm.TenDanhMuc.Trim().ToLower() == txtTenDanhMuc.Text.Trim().ToLower()))
                {
                    MessageBox.Show("Tên danh mục đã tồn tại!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDanhMuc.Focus();
                    return;
                }

                // Tạo danh mục mới
                DanhMuc danhMuc = new DanhMuc
                {
                    TenDanhMuc = txtTenDanhMuc.Text.Trim()
                };

                // Thêm vào database
                if (DanhMucBUS.Instance.Insert(danhMuc))
                {
                    MessageBox.Show("Thêm danh mục thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhMuc();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Thêm danh mục thất bại!", "Lỗi",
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
                if (string.IsNullOrWhiteSpace(txtMaDanhMuc.Text))
                {
                    MessageBox.Show("Vui lòng chọn danh mục cần sửa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTenDanhMuc.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên danh mục!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDanhMuc.Focus();
                    return;
                }

                // Kiểm tra trùng tên (trừ chính nó)
                int maDanhMuc = int.Parse(txtMaDanhMuc.Text);
                List<DanhMuc> existing = DanhMucBUS.Instance.GetAll();
                if (existing.Exists(dm => dm.MaDanhMuc != maDanhMuc && 
                    dm.TenDanhMuc.Trim().ToLower() == txtTenDanhMuc.Text.Trim().ToLower()))
                {
                    MessageBox.Show("Tên danh mục đã tồn tại!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDanhMuc.Focus();
                    return;
                }

                // Xác nhận
                DialogResult result = MessageBox.Show("Bạn có chắc muốn cập nhật danh mục này?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Tạo đối tượng danh mục
                    DanhMuc danhMuc = new DanhMuc
                    {
                        MaDanhMuc = maDanhMuc,
                        TenDanhMuc = txtTenDanhMuc.Text.Trim()
                    };

                    // Cập nhật
                    if (DanhMucBUS.Instance.Update(danhMuc))
                    {
                        MessageBox.Show("Cập nhật danh mục thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhMuc();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật danh mục thất bại!", "Lỗi",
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
                if (string.IsNullOrWhiteSpace(txtMaDanhMuc.Text))
                {
                    MessageBox.Show("Vui lòng chọn danh mục cần xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác nhận
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc muốn xóa danh mục '{txtTenDanhMuc.Text}'?\n" +
                    "Lưu ý: Danh mục đã có món ăn sẽ không thể xóa!",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    int maDanhMuc = int.Parse(txtMaDanhMuc.Text);

                    // Xóa
                    if (DanhMucBUS.Instance.Delete(maDanhMuc))
                    {
                        MessageBox.Show("Xóa danh mục thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhMuc();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("Xóa danh mục thất bại!\nDanh mục có thể đang được sử dụng bởi món ăn.", "Lỗi",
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

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearInputs();
            LoadDanhMuc();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearInputs()
        {
            txtMaDanhMuc.Clear();
            txtTenDanhMuc.Clear();
            txtMaDanhMuc.Enabled = true;
            txtTenDanhMuc.Focus();
        }
    }
}
