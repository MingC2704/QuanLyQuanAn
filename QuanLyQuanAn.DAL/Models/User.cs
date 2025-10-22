using System;

namespace QuanLyQuanAn.DAL.Models
{
    /// <summary>
    /// Model ??i di?n cho b?ng Users trong database
    /// </summary>
    public class User
    {
        public int MaUser { get; set; }
        public string TaiKhoan { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayCapNhat { get; set; }

        public User()
        {
            TrangThai = true;
            NgayTao = DateTime.Now;
            VaiTro = "NhanVien";
        }
    }
}
