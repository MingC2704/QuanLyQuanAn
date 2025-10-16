using System;

namespace QuanLyQuanAn.DAL.Models
{
    /// <summary>
    /// Lớp đại diện cho Chi tiết hóa đơn (món ăn trong hóa đơn)
    /// </summary>
    public class ChiTietHoaDon
    {
        public int MaChiTiet { get; set; }
        public int MaHoaDon { get; set; }
        public int MaMonAn { get; set; }
        public string TenMonAn { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
        public string GhiChu { get; set; }
        public DateTime ThoiGianGoi { get; set; }

        public ChiTietHoaDon()
        {
            SoLuong = 1;
            ThoiGianGoi = DateTime.Now;
        }

        public ChiTietHoaDon(int maHoaDon, int maMonAn, string tenMonAn, decimal donGia, int soLuong)
        {
            MaHoaDon = maHoaDon;
            MaMonAn = maMonAn;
            TenMonAn = tenMonAn;
            DonGia = donGia;
            SoLuong = soLuong;
            ThanhTien = donGia * soLuong;
            ThoiGianGoi = DateTime.Now;
        }

        public void TinhThanhTien()
        {
            ThanhTien = DonGia * SoLuong;
        }
    }
}
