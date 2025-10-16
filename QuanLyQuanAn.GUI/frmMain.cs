using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using QuanLyQuanAn.BUS;
using QuanLyQuanAn.DAL.Models;
using QuanLyQuanAn.DAL.DAO; // ✅ THÊM: Để dùng KhachHangDAO

namespace QuanLyQuanAn.GUI
{
    public partial class frmMain : Form
    {
        private HoaDon hoaDonHienTai;
        private int maBanHienTai = 1; // Mặc định bàn 1
        private List<ChiTietHoaDon> danhSachChiTiet = new List<ChiTietHoaDon>();

        public frmMain()
        {
            InitializeComponent();
            InitializeOrderList();
            LoadDateTime();
            LoadMonAnButtons();
            
            // ✅ THÊM: Cho phép chọn bàn trước khi bắt đầu
            if (ChonBan())
            {
                TaoHoaDonMoi();
            }
            else
            {
                // Nếu không chọn bàn, mặc định bàn 1
                maBanHienTai = 1;
                TaoHoaDonMoi();
            }
        }

        /// <summary>
        /// Hiển thị form chọn bàn
        /// </summary>
        private bool ChonBan()
        {
            try
            {
                using (frmTableManagement frmTable = new frmTableManagement())
                {
                    if (frmTable.ShowDialog() == DialogResult.OK)
                    {
                        maBanHienTai = frmTable.SelectedTableID;
                        lblBan.Text = frmTable.SelectedTableName;
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn bàn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return false;
        }

        private void InitializeOrderList()
        {
            lvOrderList.View = View.Details;
            lvOrderList.FullRowSelect = true;
            lvOrderList.GridLines = true;
            
            lvOrderList.Columns.Add("STT", 40);
            lvOrderList.Columns.Add("Tên món", 200);
            lvOrderList.Columns.Add("SL", 50);
            lvOrderList.Columns.Add("Đơn giá", 100);
            lvOrderList.Columns.Add("Thành tiền", 120);
        }

        private void LoadDateTime()
        {
            Timer timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, e) => {
                lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };
            timer.Start();
            lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void LoadMonAnButtons()
        {
            // ✅ Gán Tag đúng với MaMonAn trong database (1-16)
            // Event handlers đã được gán trong Designer
            
            // Khai vị (MaDanhMuc = 1)
            btnGoiCuon.Tag = 1;      // Gỏi cuốn
            btnNemRan.Tag = 2;       // Nem rán
            btnSaLach.Tag = 3;       // Salad
            btnGoiNgo.Tag = 4;       // Gỏi ngó sen
            
            // Món chính (MaDanhMuc = 2)
            btnComChien.Tag = 5;     // Cơm chiên
            btnMi.Tag = 6;           // Mì xào
            btnPho.Tag = 7;          // Phở bò
            btnBanhMi.Tag = 8;       // Bánh mì
            
            // Ăn vặt (MaDanhMuc = 3)
            btnBanhNgot.Tag = 9;     // Bánh ngọt
            btnKemDaBao.Tag = 10;    // Kem đá bào
            btnTraCaPhe.Tag = 11;    // Trà - Cà phê (tạm thời để ở đây)
            btnBanhBaoSuon.Tag = 14; // Bánh bao sườn
            
            // Đồ uống (MaDanhMuc = 4)
            btnBia.Tag = 12;         // Bia
            btnNuocNgot.Tag = 13;    // Nước ngọt
            
            // ✅ LƯU Ý: btnTraCaPhe (Tag=11) thực ra là Trà-Cà phê (Đồ uống)
            // Nếu muốn thêm button mới, dùng Tag 15 (Sinh tố) và 16 (Nước suối)
        }

        private void TaoHoaDonMoi()
        {
            try
            {
                // ✅ SỬA: Thử lấy hóa đơn chưa thanh toán trước
                hoaDonHienTai = HoaDonBUS.Instance.GetUnpaidByTable(maBanHienTai);
                
                if (hoaDonHienTai == null)
                {
                    // Chưa có hóa đơn, tạo mới
                    int maHoaDon = HoaDonBUS.Instance.TaoHoaDonMoi(maBanHienTai);
                    
                    if (maHoaDon > 0)
                    {
                        hoaDonHienTai = HoaDonBUS.Instance.GetByID(maHoaDon);
                    }
                    
                    // ✅ THÊM: Nếu vẫn null, thử lấy lại từ database
                    if (hoaDonHienTai == null)
                    {
                        hoaDonHienTai = HoaDonBUS.Instance.GetUnpaidByTable(maBanHienTai);
                    }
                    
                    // ✅ THÊM: Log để debug
                    if (hoaDonHienTai == null)
                    {
                        System.Diagnostics.Debug.WriteLine($"CẢNH BÁO: Không thể tạo/lấy hóa đơn cho bàn {maBanHienTai}");
                    }
                }
                
                // Cập nhật UI
                if (hoaDonHienTai != null)
                {
                    lblBan.Text = $"Bàn {maBanHienTai:D2}";
                }
                else
                {
                    lblBan.Text = $"Bàn {maBanHienTai:D2} - Lỗi hóa đơn";
                }
                
                UpdateOrderList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo hóa đơn: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ThemMonVaoOrder(int maMonAn)
        {
            try
            {
                // ✅ SỬA: Đảm bảo có hóa đơn trước khi thêm món
                if (hoaDonHienTai == null)
                {
                    TaoHoaDonMoi();
                }
                
                // Kiểm tra lần nữa sau khi tạo
                if (hoaDonHienTai == null)
                {
                    MessageBox.Show("Không thể tạo hóa đơn. Vui lòng kiểm tra kết nối database!", 
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool success = HoaDonBUS.Instance.ThemMonVaoHoaDon(hoaDonHienTai.MaHoaDon, maMonAn, 1);
                
                if (success)
                {
                    UpdateOrderList();
                }
                else
                {
                    MessageBox.Show("Không thể thêm món!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm món: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOrderList()
        {
            try
            {
                lvOrderList.Items.Clear();
                
                // ✅ Kiểm tra null trước
                if (hoaDonHienTai == null)
                {
                    // Thử lấy lại hóa đơn
                    hoaDonHienTai = HoaDonBUS.Instance.GetUnpaidByTable(maBanHienTai);
                    
                    if (hoaDonHienTai == null)
                    {
                        lblTongTien.Text = "0";
                        lblGiamGia.Text = "0";
                        lblThanhToan.Text = "0";
                        return;
                    }
                }

                danhSachChiTiet = HoaDonBUS.Instance.GetChiTietHoaDon(hoaDonHienTai.MaHoaDon);
                int stt = 1;

                foreach (var item in danhSachChiTiet)
                {
                    ListViewItem lvi = new ListViewItem(stt.ToString());
                    lvi.SubItems.Add(item.TenMonAn);
                    lvi.SubItems.Add(item.SoLuong.ToString());
                    lvi.SubItems.Add(item.DonGia.ToString("#,##0"));
                    lvi.SubItems.Add(item.ThanhTien.ToString("#,##0"));
                    lvi.Tag = item.MaChiTiet;
                    
                    lvOrderList.Items.Add(lvi);
                    stt++;
                }

                // Cập nhật hóa đơn từ database
                hoaDonHienTai = HoaDonBUS.Instance.GetUnpaidByTable(maBanHienTai);
                
                if (hoaDonHienTai != null)
                {
                    lblTongTien.Text = hoaDonHienTai.TongTien.ToString("#,##0");
                    lblGiamGia.Text = hoaDonHienTai.GiamGia.ToString("#,##0");
                    lblThanhToan.Text = hoaDonHienTai.ThanhTien.ToString("#,##0");
                }
                else
                {
                    lblTongTien.Text = "0";
                    lblGiamGia.Text = "0";
                    lblThanhToan.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật danh sách: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handlers cho món ăn - KHÔNG CẦN DUPLICATE
        private void btnMonAn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.Tag != null)
            {
                int maMonAn = Convert.ToInt32(btn.Tag);
                ThemMonVaoOrder(maMonAn);
            }
        }

        // Xóa tất cả duplicate event handlers (đã có trong Designer)
        // private void btnGoiCuon_Click...
        // private void btnNemRan_Click...
        // ... etc

        // Xóa món
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvOrderList.SelectedItems.Count > 0)
            {
                var selectedItem = lvOrderList.SelectedItems[0];
                int maChiTiet = Convert.ToInt32(selectedItem.Tag);
                
                if (MessageBox.Show("Bạn có chắc muốn xóa món này?", "Xác nhận", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    HoaDonBUS.Instance.XoaMonKhoiHoaDon(maChiTiet);
                    UpdateOrderList();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Giảm giá
        private void btnGiamGia_Click(object sender, EventArgs e)
        {
            if (hoaDonHienTai == null)
            {
                MessageBox.Show("Chưa có hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string input = ShowInputDialog("Nhập số tiền hoặc % giảm giá:\n(VD: 10 = 10%, 50000 = 50,000đ)", "Giảm giá", "0");

            if (decimal.TryParse(input, out decimal giamGia))
            {
                HoaDonBUS.Instance.ApDungGiamGia(hoaDonHienTai.MaHoaDon, giamGia);
                UpdateOrderList();
            }
        }

        // Thanh toán
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                if (hoaDonHienTai == null || danhSachChiTiet.Count == 0)
                {
                    MessageBox.Show("Chưa có món ăn nào!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tính điểm tích lũy nếu có khách hàng
                int diemTichLuy = 0;
                string thongTinKhachHang = "";
                
                if (hoaDonHienTai.MaKhachHang.HasValue && hoaDonHienTai.MaKhachHang.Value > 0)
                {
                    var khachHang = KhachHangDAO.Instance.GetByID(hoaDonHienTai.MaKhachHang.Value);
                    if (khachHang != null)
                    {
                        // Tính điểm tích lũy: 10,000đ = 1 điểm
                        diemTichLuy = (int)(hoaDonHienTai.ThanhTien / 10000);
                        thongTinKhachHang = $"\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                                          $"👤 Khách hàng: {khachHang.TenKhachHang}\n" +
                                          $"💎 Hạng: {khachHang.LoaiThanhVien}\n" +
                                          $"⭐ Điểm hiện có: {khachHang.DiemTichLuy:#,##0}\n" +
                                          $"🎁 Tích thêm: +{diemTichLuy} điểm\n" +
                                          $"✨ Tổng sau: {khachHang.DiemTichLuy + diemTichLuy:#,##0} điểm\n";
                    }
                }

                string message = $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                               $"🧾 HÓA ĐƠN {lblBan.Text}\n" +
                               $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                               $"💰 Tổng tiền: {hoaDonHienTai.TongTien:#,##0} VNĐ\n" +
                               $"💸 Giảm giá: {hoaDonHienTai.GiamGia:#,##0} VNĐ\n" +
                               $"💳 Thanh toán: {hoaDonHienTai.ThanhTien:#,##0} VNĐ\n" +
                               thongTinKhachHang +
                               $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n" +
                               $"Xác nhận thanh toán?";

                if (MessageBox.Show(message, "Thanh toán", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bool success = HoaDonBUS.Instance.ThanhToan(hoaDonHienTai.MaHoaDon, "Tiền mặt");
                    
                    if (success)
                    {
                        // Tích điểm cho khách hàng
                        if (hoaDonHienTai.MaKhachHang.HasValue && hoaDonHienTai.MaKhachHang.Value > 0 && diemTichLuy > 0)
                        {
                            try
                            {
                                KhachHangBUS.Instance.TichDiem(
                                    hoaDonHienTai.MaKhachHang.Value,
                                    hoaDonHienTai.ThanhTien,
                                    hoaDonHienTai.MaHoaDon);
                            }
                            catch (Exception ex)
                            {
                                // Log lỗi nhưng vẫn cho thanh toán thành công
                                System.Diagnostics.Debug.WriteLine($"Lỗi tích điểm: {ex.Message}");
                            }
                        }

                        // ✅ SỬA: Cập nhật trạng thái bàn về trống
                        BanBUS.Instance.UpdateStatus(maBanHienTai, "Trống", null);

                        string thanhCong = "✅ Thanh toán thành công!";
                        if (diemTichLuy > 0)
                        {
                            thanhCong += $"\n\n🎁 Đã tích {diemTichLuy} điểm cho khách hàng!";
                        }

                        MessageBox.Show(thanhCong, "Thành công", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // ✅ THÊM: Xóa hóa đơn hiện tại và reset
                        hoaDonHienTai = null;
                        danhSachChiTiet.Clear();
                        lvOrderList.Items.Clear();
                        lblTongTien.Text = "0";
                        lblGiamGia.Text = "0";
                        lblThanhToan.Text = "0";
                        
                        // ✅ THÊM: Sau khi thanh toán, hỏi chọn bàn tiếp theo
                        if (MessageBox.Show("Chọn bàn tiếp theo?", "Tiếp tục phục vụ",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            if (ChonBan())
                            {
                                // ✅ SỬA: Sau khi chọn bàn, phải load/tạo hóa đơn
                                // Thử lấy hóa đơn của bàn mới trước
                                hoaDonHienTai = HoaDonBUS.Instance.GetUnpaidByTable(maBanHienTai);
                                
                                if (hoaDonHienTai == null)
                                {
                                    // Bàn chưa có hóa đơn, tạo mới
                                    TaoHoaDonMoi();
                                }
                                else
                                {
                                    // Bàn đã có hóa đơn, load lên
                                    UpdateOrderList();
                                }
                            }
                            else
                            {
                                // Nếu không chọn được bàn, tạo hóa đơn mới cho bàn hiện tại
                                TaoHoaDonMoi();
                            }
                        }
                        else
                        {
                            // Tạo hóa đơn mới cho bàn hiện tại
                            TaoHoaDonMoi();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thanh toán: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Chuyển bàn
        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (hoaDonHienTai == null)
                {
                    MessageBox.Show("Chưa có hóa đơn để chuyển!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ✅ SỬA: Sử dụng form chọn bàn
                using (frmTableManagement frmTable = new frmTableManagement())
                {
                    frmTable.Text = "Chuyển đến bàn";
                    
                    if (frmTable.ShowDialog() == DialogResult.OK)
                    {
                        int banMoi = frmTable.SelectedTableID;
                        
                        if (banMoi == maBanHienTai)
                        {
                            MessageBox.Show("Bàn đích trùng với bàn hiện tại!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Kiểm tra bàn đích có trống không
                        Ban ban = BanBUS.Instance.GetByID(banMoi);
                        if (ban == null)
                        {
                            MessageBox.Show("Bàn không tồn tại!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (ban.TrangThai != "Trống")
                        {
                            MessageBox.Show($"Bàn {ban.TenBan} đang {ban.TrangThai}!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Cập nhật hóa đơn sang bàn mới
                        hoaDonHienTai.MaBan = banMoi;
                        bool success = HoaDonBUS.Instance.CapNhatBan(hoaDonHienTai.MaHoaDon, banMoi);

                        if (success)
                        {
                            // Cập nhật trạng thái bàn cũ về trống
                            BanBUS.Instance.UpdateStatus(maBanHienTai, "Trống", null);
                            
                            // Cập nhật trạng thái bàn mới
                            BanBUS.Instance.UpdateStatus(banMoi, "Có khách", DateTime.Now);

                            MessageBox.Show($"Đã chuyển từ {lblBan.Text} sang {ban.TenBan}!", 
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                            maBanHienTai = banMoi;
                            lblBan.Text = ban.TenBan;
                            UpdateOrderList();
                        }
                        else
                        {
                            MessageBox.Show("Không thể chuyển bàn!", "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chuyển bàn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Các chức năng khác
        private void btnCongDon_Click(object sender, EventArgs e)
        {
            try
            {
                if (hoaDonHienTai == null)
                {
                    MessageBox.Show("Chưa có hóa đơn hiện tại!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Chọn bàn muốn gộp vào
                using (frmTableManagement frmTable = new frmTableManagement())
                {
                    frmTable.Text = "Chọn bàn để gộp vào hóa đơn hiện tại";
                    
                    if (frmTable.ShowDialog() == DialogResult.OK)
                    {
                        int banNguon = frmTable.SelectedTableID;
                        
                        if (banNguon == maBanHienTai)
                        {
                            MessageBox.Show("Không thể gộp cùng 1 bàn!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Lấy hóa đơn của bàn nguồn
                        HoaDon hoaDonNguon = HoaDonBUS.Instance.GetUnpaidByTable(banNguon);
                        
                        if (hoaDonNguon == null)
                        {
                            MessageBox.Show("Bàn này chưa có hóa đơn!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Xác nhận gộp
                        string message = $"Gộp hóa đơn từ {frmTable.SelectedTableName} vào {lblBan.Text}?\n\n" +
                                       $"Hóa đơn {frmTable.SelectedTableName}: {hoaDonNguon.TongTien:#,##0} VNĐ\n" +
                                       $"Hóa đơn {lblBan.Text}: {hoaDonHienTai.TongTien:#,##0} VNĐ\n" +
                                       $"Tổng sau gộp: {(hoaDonNguon.TongTien + hoaDonHienTai.TongTien):#,##0} VNĐ";

                        if (MessageBox.Show(message, "Xác nhận gộp đơn",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            bool success = HoaDonBUS.Instance.GopDon(hoaDonNguon.MaHoaDon, hoaDonHienTai.MaHoaDon);
                            
                            if (success)
                            {
                                // Cập nhật trạng thái bàn nguồn về trống
                                BanBUS.Instance.UpdateStatus(banNguon, "Trống", null);
                                
                                MessageBox.Show("Gộp đơn thành công!", "Thành công",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                
                                UpdateOrderList();
                            }
                            else
                            {
                                MessageBox.Show("Gộp đơn thất bại!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi gộp đơn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tách món - Tách món sang bàn khác
        private void btnTachMon_Click(object sender, EventArgs e)
        {
            try
            {
                if (hoaDonHienTai == null || danhSachChiTiet.Count == 0)
                {
                    MessageBox.Show("Chưa có món ăn để tách!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (lvOrderList.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn món cần tách!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy món được chọn
                var selectedItem = lvOrderList.SelectedItems[0];
                int maChiTiet = Convert.ToInt32(selectedItem.Tag);
                var chiTiet = danhSachChiTiet.FirstOrDefault(ct => ct.MaChiTiet == maChiTiet);
                
                if (chiTiet == null)
                {
                    MessageBox.Show("Không tìm thấy món!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Nhập số lượng muốn tách
                string input = ShowInputDialog(
                    $"Nhập số lượng {chiTiet.TenMonAn} muốn tách:\n(Hiện có: {chiTiet.SoLuong})",
                    "Tách món",
                    "1");

                if (!int.TryParse(input, out int soLuongTach) || soLuongTach <= 0)
                {
                    MessageBox.Show("Số lượng không hợp lệ!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (soLuongTach >= chiTiet.SoLuong)
                {
                    MessageBox.Show("Số lượng tách phải nhỏ hơn số lượng hiện có!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Chọn bàn đích
                using (frmTableManagement frmTable = new frmTableManagement())
                {
                    frmTable.Text = "Chọn bàn để tách món sang";
                    
                    if (frmTable.ShowDialog() == DialogResult.OK)
                    {
                        int banDich = frmTable.SelectedTableID;
                        
                        if (banDich == maBanHienTai)
                        {
                            MessageBox.Show("Không thể tách sang cùng bàn!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Xác nhận
                        string message = $"Tách {soLuongTach} {chiTiet.TenMonAn} sang {frmTable.SelectedTableName}?";
                        
                        if (MessageBox.Show(message, "Xác nhận tách món",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            bool success = HoaDonBUS.Instance.TachMon(
                                maChiTiet, 
                                banDich, 
                                soLuongTach);
                            
                            if (success)
                            {
                                MessageBox.Show("Tách món thành công!", "Thành công",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                
                                UpdateOrderList();
                            }
                            else
                            {
                                MessageBox.Show("Tách món thất bại!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tách món: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát?", "Xác nhận", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        /// <summary>
        /// Click vào label Bàn để đổi bàn nhanh
        /// </summary>
        private void lblBan_Click(object sender, EventArgs e)
        {
            btnDoiBan_Click(sender, e);
        }

        /// <summary>
        /// Đổi bàn - Chọn bàn khác để làm việc
        /// </summary>
        private void btnDoiBan_Click(object sender, EventArgs e)
        {
            try
            {
                // ✅ GIẢI PHÁP MỚI: Hiển thị context menu để chọn
                ContextMenuStrip menu = new ContextMenuStrip();
                
                // Option 1: Chọn từ bàn đang có món
                ToolStripMenuItem itemCoMon = new ToolStripMenuItem("📋 Bàn đang phục vụ", null, (s, ev) => {
                    using (frmWorkTableSwitch frmSwitch = new frmWorkTableSwitch())
                    {
                        if (frmSwitch.ShowDialog() == DialogResult.OK)
                        {
                            DoiSangBan(frmSwitch.SelectedTableID, frmSwitch.SelectedTableName);
                        }
                    }
                });
                itemCoMon.Font = new Font(itemCoMon.Font, FontStyle.Bold);
                menu.Items.Add(itemCoMon);
                
                // Option 2: Xem tất cả bàn
                ToolStripMenuItem itemTatCa = new ToolStripMenuItem("🍽️ Tất cả bàn", null, (s, ev) => {
                    using (frmTableManagement frmTable = new frmTableManagement())
                    {
                        if (frmTable.ShowDialog() == DialogResult.OK)
                        {
                            DoiSangBan(frmTable.SelectedTableID, frmTable.SelectedTableName);
                        }
                    }
                });
                menu.Items.Add(itemTatCa);
                
                // ✅ Hiển thị menu tại vị trí nút Đổi bàn hoặc label
                Control ctrl = sender as Control;
                if (ctrl != null)
                {
                    menu.Show(ctrl, new Point(0, ctrl.Height));
                }
                else
                {
                    menu.Show(Cursor.Position);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đổi bàn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        /// <summary>
        /// Helper method: Thực hiện đổi sang bàn mới
        /// </summary>
        private void DoiSangBan(int banMoi, string tenBanMoi)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== ĐỔI SANG BÀN {banMoi} ===");
                
                // Chuyển sang bàn mới
                maBanHienTai = banMoi;
                lblBan.Text = tenBanMoi;
                
                // ✅ Lấy hóa đơn của bàn mới
                hoaDonHienTai = HoaDonBUS.Instance.GetUnpaidByTable(maBanHienTai);
                
                if (hoaDonHienTai == null)
                {
                    // Tạo hóa đơn mới
                    int maHoaDon = HoaDonBUS.Instance.TaoHoaDonMoi(maBanHienTai);
                    
                    if (maHoaDon > 0)
                    {
                        hoaDonHienTai = HoaDonBUS.Instance.GetByID(maHoaDon);
                    }
                    
                    // Retry nếu cần
                    if (hoaDonHienTai == null)
                    {
                        System.Threading.Thread.Sleep(100);
                        hoaDonHienTai = HoaDonBUS.Instance.GetUnpaidByTable(maBanHienTai);
                    }
                }
                
                // ✅ Cập nhật UI
                UpdateOrderList();
                
                // ✅ Toast notification thay vì MessageBox
                if (hoaDonHienTai != null)
                {
                    lblBan.BackColor = Color.LightGreen;
                    System.Threading.Tasks.Task.Delay(500).ContinueWith(t => 
                    {
                        if (!this.IsDisposed && lblBan != null)
                        {
                            this.Invoke(new Action(() => {
                                lblBan.BackColor = Color.Transparent;
                            }));
                        }
                    });
                    
                    System.Diagnostics.Debug.WriteLine($"=== THÀNH CÔNG: {tenBanMoi} - Hóa đơn #{hoaDonHienTai.MaHoaDon} ===");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== LỖI: {ex.Message} ===");
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Custom InputDialog
        private string ShowInputDialog(string text, string caption, string defaultValue = "")
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 180,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };
            
            Label textLabel = new Label() { Left = 20, Top = 20, Width = 350, Height = 40, Text = text };
            TextBox textBox = new TextBox() { Left = 20, Top = 65, Width = 350, Text = defaultValue };
            Button confirmation = new Button() { Text = "OK", Left = 200, Width = 80, Top = 100, DialogResult = DialogResult.OK };
            Button cancel = new Button() { Text = "Hủy", Left = 290, Width = 80, Top = 100, DialogResult = DialogResult.Cancel };
            
            confirmation.Click += (sender, e) => { prompt.Close(); };
            cancel.Click += (sender, e) => { prompt.Close(); };
            
            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;
            
            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : defaultValue;
        }

        // ✅ THÊM: Chọn bàn nhanh bằng số (1-9)
        private void btnChonBanNhanh_Click(object sender, EventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                if (btn == null) return;

                // Lấy số bàn từ text "Bàn X"
                string text = btn.Text.Replace("Bàn", "").Trim();
                if (!int.TryParse(text, out int soBan))
                    return;

                // Xác nhận chuyển bàn
                if (hoaDonHienTai != null && danhSachChiTiet.Count > 0)
                {
                    var result = MessageBox.Show(
                        $"Đổi từ {lblBan.Text} sang Bàn {soBan:D2}?\n\n" +
                        $"Hóa đơn hiện tại sẽ được lưu.",
                        "Xác nhận đổi bàn",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    
                    if (result != DialogResult.Yes)
                        return;
                }

                // Đổi sang bàn mới
                DoiSangBan(soBan, $"Bàn {soBan:D2}");
                
                System.Diagnostics.Debug.WriteLine($"Chọn nhanh: Bàn {soBan}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn bàn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ XÓA: Xóa method btnGhiChu_Click (không cần nữa)
        // private void btnGhiChu_Click(object sender, EventArgs e) { ... }

        // ✅ XÓA: Xóa method btnDiemGiam_Click (không cần nữa)
        // private void btnDiemGiam_Click(object sender, EventArgs e) { ... }

        // ✅ XÓA: Xóa method btnNumber_Click (không dùng số để nhập số lượng nữa)
        // private void btnNumber_Click(object sender, EventArgs e) { ... }
    }
}
