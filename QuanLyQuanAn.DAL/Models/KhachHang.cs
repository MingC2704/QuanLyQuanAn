using System;

namespace QuanLyQuanAn.DAL.Models
{
    /// <summary>
    /// Lớp đại diện cho Khách hàng thành viên
    /// </summary>
    public class KhachHang
    {
        public int MaKhachHang { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public int DiemTichLuy { get; set; }
        public string LoaiThanhVien { get; set; } // "Đồng", "Bạc", "Vàng", "Kim Cương"
        public DateTime NgayDangKy { get; set; }
        public DateTime? NgaySinhNhat { get; set; }
        public string GhiChu { get; set; }

        public KhachHang()
        {
            DiemTichLuy = 0;
            LoaiThanhVien = "Đồng";
            NgayDangKy = DateTime.Now;
        }

        /// <summary>
        /// Tính điểm tích lũy từ số tiền (1 điểm = 10,000 VNĐ)
        /// </summary>
        public int TinhDiemTuTien(decimal soTien)
        {
            return (int)(soTien / 10000);
        }

        /// <summary>
        /// Tính tiền giảm từ điểm (1 điểm = 1,000 VNĐ giảm)
        /// </summary>
        public decimal TinhTienTuDiem(int soDiem)
        {
            return soDiem * 1000;
        }

        /// <summary>
        /// Cập nhật loại thành viên dựa trên điểm
        /// </summary>
        public void CapNhatLoaiThanhVien()
        {
            if (DiemTichLuy >= 1000)
                LoaiThanhVien = "Kim Cương";
            else if (DiemTichLuy >= 500)
                LoaiThanhVien = "Vàng";
            else if (DiemTichLuy >= 200)
                LoaiThanhVien = "Bạc";
            else
                LoaiThanhVien = "Đồng";
        }

        /// <summary>
        /// Lấy % giảm giá theo loại thành viên
        /// </summary>
        public decimal GetPhanTramGiamGia()
        {
            switch (LoaiThanhVien)
            {
                case "Kim Cương": return 15;
                case "Vàng": return 10;
                case "Bạc": return 5;
                default: return 0;
            }
        }
    }
}
