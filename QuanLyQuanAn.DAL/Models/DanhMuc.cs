using System;

namespace QuanLyQuanAn.DAL.Models
{
    /// <summary>
    /// Lớp đại diện cho Danh Mục Món Ăn
    /// </summary>
    public class DanhMuc
    {
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; }
        public string MauSac { get; set; } // Mã màu hex để hiển thị
        public string MoTa { get; set; }

        public DanhMuc()
        {
        }

        public DanhMuc(int maDanhMuc, string tenDanhMuc, string mauSac)
        {
            MaDanhMuc = maDanhMuc;
            TenDanhMuc = tenDanhMuc;
            MauSac = mauSac;
        }

        // Enum cho các danh mục có sẵn
        public enum LoaiDanhMuc
        {
            KhaiVi = 1,
            MonChinh = 2,
            AnVat = 3,
            DoUong = 4,
            TrangMieng = 5
        }
    }
}
