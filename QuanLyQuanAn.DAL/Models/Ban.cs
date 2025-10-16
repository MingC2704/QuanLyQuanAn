using System;

namespace QuanLyQuanAn.DAL.Models
{
    /// <summary>
    /// Lớp đại diện cho Bàn ăn
    /// </summary>
    public class Ban
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public int SoChoNgoi { get; set; }
        public string TrangThai { get; set; } // "Trống", "Có khách", "Đã đặt"
        public string ViTri { get; set; }
        public DateTime? GioVao { get; set; }

        public Ban()
        {
            TrangThai = "Trống";
            SoChoNgoi = 4;
        }

        public Ban(int maBan, string tenBan, int soChoNgoi, string viTri)
        {
            MaBan = maBan;
            TenBan = tenBan;
            SoChoNgoi = soChoNgoi;
            ViTri = viTri;
            TrangThai = "Trống";
        }

        public bool IsTrong()
        {
            return TrangThai == "Trống";
        }
    }
}
