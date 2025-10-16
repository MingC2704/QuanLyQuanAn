using System;

namespace QuanLyQuanAn.DAL.Models
{
    /// <summary>
    /// Lớp đại diện cho Món Ăn
    /// </summary>
    public class MonAn
    {
        public int MaMonAn { get; set; }
        public string TenMonAn { get; set; }
        public int MaDanhMuc { get; set; }
        public decimal DonGia { get; set; }
        public string HinhAnh { get; set; }
        public string MoTa { get; set; }
        public string TrangThai { get; set; }  // "Còn" hoặc "Hết"

        public MonAn()
        {
            TrangThai = "Còn";
            DonGia = 0;
        }

        public MonAn(int maMonAn, string tenMonAn, int maDanhMuc, decimal donGia)
        {
            MaMonAn = maMonAn;
            TenMonAn = tenMonAn;
            MaDanhMuc = maDanhMuc;
            DonGia = donGia;
            TrangThai = "Còn";
        }
    }
}
