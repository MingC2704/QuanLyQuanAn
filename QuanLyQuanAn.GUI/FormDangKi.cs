using System;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;

namespace QuanLyQuanAn.GUI
{
    public partial class FormDangKi : Form
    {
        public FormDangKi()
        {
            InitializeComponent();
        }

        private void FormDangKi_Load(object sender, EventArgs e)
        {
            txtTaiKhoan.Focus();
        }

        private void btnDangKi_Click(object sender, EventArgs e)
        {
            try
            {
                string taiKhoan = txtTaiKhoan.Text.Trim();
                string matKhau = txtMatKhau.Text;
                string xacNhanMatKhau = txtXacNhanMatKhau.Text;
                string hoTen = txtHoTen.Text.Trim();
                string email = txtEmail.Text.Trim();
                string soDienThoai = txtSoDienThoai.Text.Trim();

                // Đăng ký
                bool result = UserBUS.Instance.Register(
                    taiKhoan, 
                    matKhau, 
                    xacNhanMatKhau, 
                    hoTen, 
                    email, 
                    soDienThoai
                );

                if (result)
                {
                    MessageBox.Show(
                        "Đăng ký tài khoản thành công!\n" +
                        "Bạn có thể đăng nhập ngay bây giờ.",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Đăng ký thất bại. Vui lòng thử lại!",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Không làm gì
        }
    }
}
