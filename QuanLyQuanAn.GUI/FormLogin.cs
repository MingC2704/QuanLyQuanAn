using System;
using System.Windows.Forms;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.GUI
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            
            // Set password character
            txtbMatKhau.PasswordChar = '*';
            
            // Set Enter key handlers
            txtbTaiKhoan.KeyDown += TxtbTaiKhoan_KeyDown;
            txtbMatKhau.KeyDown += TxtbMatKhau_KeyDown;
        }

        private void TxtbTaiKhoan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtbMatKhau.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void TxtbMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            txtbTaiKhoan.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string taiKhoan = txtbTaiKhoan.Text.Trim();
                string matKhau = txtbMatKhau.Text;

                // Validate input
                if (string.IsNullOrWhiteSpace(taiKhoan))
                {
                    MessageBox.Show("Vui lòng nhập tài khoản!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtbTaiKhoan.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(matKhau))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtbMatKhau.Focus();
                    return;
                }

                // Đăng nhập qua BUS
                User user = UserBUS.Instance.Login(taiKhoan, matKhau);

                if (user != null)
                {
                    // Đăng nhập thành công
                    MessageBox.Show(
                        $"Đăng nhập thành công!\nChào mừng {user.HoTen ?? user.TaiKhoan}",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Lưu thông tin user vào session (có thể dùng static class)
                    SessionUser.CurrentUser = user;

                    this.Hide();
                    FormMain formMain = new FormMain();
                    formMain.ShowDialog();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi đăng nhập",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtbMatKhau.Clear();
                txtbTaiKhoan.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở form đăng ký
            FormDangKi formDangKi = new FormDangKi();
            if (formDangKi.ShowDialog() == DialogResult.OK)
            {
                // Sau khi đăng ký thành công, có thể tự động điền tài khoản
                MessageBox.Show(
                    "Vui lòng đăng nhập với tài khoản vừa tạo!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    }

    /// <summary>
    /// Class lưu thông tin user hiện tại (Session)
    /// </summary>
    public static class SessionUser
    {
        public static User CurrentUser { get; set; }
    }
}
