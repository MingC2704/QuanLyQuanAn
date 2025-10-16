using System;
using QuanLyQuanAn.DAL.Models;
using QuanLyQuanAn.DAL.DAO;

namespace QuanLyQuanAn.BUS
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ Khách Hàng và Tích Điểm
    /// </summary>
    public class KhachHangBUS
    {
        private static volatile KhachHangBUS instance;
        private static readonly object lockObject = new object();

        public static KhachHangBUS Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new KhachHangBUS();
                        }
                    }
                }
                return instance;
            }
        }

        private KhachHangBUS() { }

        /// <summary>
        /// Tìm hoặc tạo mới khách hàng theo SĐT
        /// </summary>
        public KhachHang GetOrCreateByPhone(string soDienThoai, string tenKhachHang = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(soDienThoai))
                    throw new Exception("Số điện thoại không được để trống");

                // Tìm khách hàng
                var khachHang = KhachHangDAO.Instance.GetByPhone(soDienThoai);

                // Nếu chưa có, tạo mới
                if (khachHang == null)
                {
                    khachHang = new KhachHang
                    {
                        TenKhachHang = tenKhachHang ?? "Khách hàng " + soDienThoai,
                        SoDienThoai = soDienThoai,
                        DiemTichLuy = 0,
                        LoaiThanhVien = "Đồng",
                        NgayDangKy = DateTime.Now
                    };

                    int maKH = KhachHangDAO.Instance.Insert(khachHang);
                    khachHang.MaKhachHang = maKH;
                }

                return khachHang;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy thông tin khách hàng: " + ex.Message);
            }
        }

        /// <summary>
        /// Sử dụng điểm để giảm giá
        /// </summary>
        public decimal SuDungDiem(int maKhachHang, int diemSuDung, int maHoaDon)
        {
            try
            {
                if (diemSuDung <= 0)
                    throw new Exception("Số điểm sử dụng phải lớn hơn 0");

                var khachHang = KhachHangDAO.Instance.GetByID(maKhachHang);
                if (khachHang == null)
                    throw new Exception("Không tìm thấy khách hàng");

                if (diemSuDung > khachHang.DiemTichLuy)
                    throw new Exception($"Khách hàng chỉ có {khachHang.DiemTichLuy} điểm");

                // Quy đổi: 1 điểm = 1,000 VNĐ
                decimal tienGiam = diemSuDung * 1000;

                // Trừ điểm
                int diemTruoc = khachHang.DiemTichLuy;
                int diemSau = diemTruoc - diemSuDung;
                
                KhachHangDAO.Instance.UpdateDiem(maKhachHang, diemSau);

                // Lưu lịch sử
                KhachHangDAO.Instance.SaveLichSuDiem(
                    maKhachHang, 
                    maHoaDon, 
                    "Sử dụng", 
                    -diemSuDung, 
                    diemTruoc, 
                    diemSau,
                    $"Sử dụng {diemSuDung} điểm = {tienGiam:#,##0}đ");

                return tienGiam;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Sử dụng điểm: " + ex.Message);
            }
        }

        /// <summary>
        /// Tích điểm từ hóa đơn
        /// </summary>
        public int TichDiem(int maKhachHang, decimal tongTien, int maHoaDon)
        {
            try
            {
                if (tongTien <= 0)
                    return 0;

                var khachHang = KhachHangDAO.Instance.GetByID(maKhachHang);
                if (khachHang == null)
                    throw new Exception("Không tìm thấy khách hàng");

                // Quy đổi: 10,000 VNĐ = 1 điểm
                int diemTichLuy = (int)(tongTien / 10000);

                if (diemTichLuy <= 0)
                    return 0;

                // Cộng điểm
                int diemTruoc = khachHang.DiemTichLuy;
                int diemSau = diemTruoc + diemTichLuy;

                KhachHangDAO.Instance.UpdateDiem(maKhachHang, diemSau);

                // Cập nhật loại thành viên
                string loaiMoi = XacDinhLoaiThanhVien(diemSau);
                if (loaiMoi != khachHang.LoaiThanhVien)
                {
                    KhachHangDAO.Instance.UpdateLoaiThanhVien(maKhachHang, loaiMoi);
                }

                // Lưu lịch sử
                KhachHangDAO.Instance.SaveLichSuDiem(
                    maKhachHang,
                    maHoaDon,
                    "Tích điểm",
                    diemTichLuy,
                    diemTruoc,
                    diemSau,
                    $"Tích {diemTichLuy} điểm từ hóa đơn {tongTien:#,##0}đ");

                return diemTichLuy;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Tích điểm: " + ex.Message);
            }
        }

        /// <summary>
        /// Xác định loại thành viên dựa trên điểm
        /// </summary>
        private string XacDinhLoaiThanhVien(int diemTichLuy)
        {
            if (diemTichLuy >= 1000) return "Kim Cương";
            if (diemTichLuy >= 500) return "Vàng";
            if (diemTichLuy >= 200) return "Bạc";
            return "Đồng";
        }

        /// <summary>
        /// Lấy % giảm giá theo loại thành viên
        /// </summary>
        public decimal GetPhanTramGiamGia(string loaiThanhVien)
        {
            switch (loaiThanhVien)
            {
                case "Kim Cương": return 15;
                case "Vàng": return 10;
                case "Bạc": return 5;
                default: return 0;
            }
        }

        /// <summary>
        /// Tính tiền giảm theo % thành viên
        /// </summary>
        public decimal TinhGiamGiaThanhVien(string loaiThanhVien, decimal tongTien)
        {
            decimal phanTram = GetPhanTramGiamGia(loaiThanhVien);
            return tongTien * phanTram / 100;
        }
    }
}
