using System;
using System.Windows.Forms;

namespace QuanLyQuanAn.GUI
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            // Có thể thêm code khởi tạo ở đây
        }

        // Mở form bán hàng
        private void bánHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormBanHang());
        }

        // Mở form quản lý bàn
        private void quảnLýBànToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLBAN());
        }

        // Mở form quản lý món ăn
        private void quảnLýMónĂnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormQLMonAn());
        }

        // Mở form thống kê
        private void thốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormReport());
        }

        // Helper method để mở form con trong MDI
        private void OpenChildForm(Form childForm)
        {
            // Đóng tất cả form con đang mở
            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }

            // Mở form mới
            childForm.MdiParent = this;
            childForm.WindowState = FormWindowState.Maximized;
            childForm.Show();
        }

        // Đăng xuất
        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
                FormLogin formLogin = new FormLogin();
                formLogin.Show();
            }
        }

        // Thoát ứng dụng
        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
