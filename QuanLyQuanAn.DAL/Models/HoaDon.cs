using System;

namespace QuanLyQuanAn.DAL.Models
{
    /// <summary>
    /// Lớp đại diện cho Hóa đơn
    /// </summary>
    public class HoaDon
    {
        public int MaHoaDon { get; set; }
        public int MaBan { get; set; }
        public int? MaKhachHang { get; set; } // ✅ THÊM: Liên kết với khách hàng
        public DateTime GioVao { get; set; }
        public DateTime? GioRa { get; set; }
        public decimal TongTien { get; set; }
        public decimal GiamGia { get; set; }
        public decimal ThanhTien { get; set; }
        public string TrangThai { get; set; } // "Chưa thanh toán", "Đã thanh toán"
        public string NguoiTao { get; set; }
        public string GhiChu { get; set; }
        public DateTime NgayTao { get; set; }
        public string PhuongThucThanhToan { get; set; }
        public bool IsGiamGiaTheoPhantTram { get; set; } // true = %, false = số tiền
        public int DiemSuDung { get; set; } // ✅ THÊM: Điểm đã sử dụng
        public int DiemTichLuy { get; set; } // ✅ THÊM: Điểm tích lũy từ hóa đơn này

        public HoaDon()
        {
            GioVao = DateTime.Now;
            TrangThai = "Chưa thanh toán";
            GiamGia = 0;
            NgayTao = DateTime.Now;
            TongTien = 0;
            ThanhTien = 0;
            IsGiamGiaTheoPhantTram = false;
        }

        public HoaDon(int maBan)
        {
            MaBan = maBan;
            GioVao = DateTime.Now;
            TrangThai = "Chưa thanh toán";
            GiamGia = 0;
            NgayTao = DateTime.Now;
            TongTien = 0;
            ThanhTien = 0;
            IsGiamGiaTheoPhantTram = false;
        }

        /// <summary>
        /// Tính thành tiền sau khi áp dụng giảm giá
        /// </summary>
        public decimal TinhThanhTien()
        {
            if (GiamGia < 0)
            {
                GiamGia = 0;
            }

            if (IsGiamGiaTheoPhantTram)
            {
                // Giảm theo % (0-100)
                if (GiamGia > 100)
                    GiamGia = 100;

                ThanhTien = TongTien * (100 - GiamGia) / 100;
            }
            else
            {
                // Giảm theo số tiền
                ThanhTien = TongTien - GiamGia;

                // Không cho phép âm
                if (ThanhTien < 0)
                    ThanhTien = 0;
            }

            return ThanhTien;
        }

        /// <summary>
        /// Áp dụng giảm giá theo phần trăm
        /// </summary>
        public void ApDungGiamGiaPhantTram(decimal phanthTram)
        {
            if (phanthTram < 0) phanthTram = 0;
            if (phanthTram > 100) phanthTram = 100;

            IsGiamGiaTheoPhantTram = true;
            GiamGia = phanthTram;
            TinhThanhTien();
        }

        /// <summary>
        /// Áp dụng giảm giá theo số tiền
        /// </summary>
        public void ApDungGiamGiaTien(decimal soTien)
        {
            if (soTien < 0) soTien = 0;
            if (soTien > TongTien) soTien = TongTien;

            IsGiamGiaTheoPhantTram = false;
            GiamGia = soTien;
            TinhThanhTien();
        }
    }
}
