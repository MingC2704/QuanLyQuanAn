using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.DAL.DAO
{
    /// <summary>
    /// Lớp truy xuất dữ liệu Hóa Đơn từ database
    /// </summary>
    public class HoaDonDAO
    {
        private static volatile HoaDonDAO instance;
        private static readonly object lockObject = new object();

        public static HoaDonDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new HoaDonDAO();
                        }
                    }
                }
                return instance;
            }
        }

        private HoaDonDAO() { }

        /// <summary>
        /// Lấy tất cả hóa đơn
        /// </summary>
        public List<HoaDon> GetAll()
        {
            List<HoaDon> list = new List<HoaDon>();
            string query = "SELECT * FROM HoaDon ORDER BY NgayTao DESC";

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query);

                foreach (DataRow row in data.Rows)
                {
                    HoaDon hd = CreateHoaDonFromRow(row);
                    list.Add(hd);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách hóa đơn: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Lấy hóa đơn theo mã
        /// </summary>
        public HoaDon GetByID(int maHoaDon)
        {
            HoaDon hd = null;
            string query = "SELECT * FROM HoaDon WHERE MaHoaDon = @MaHoaDon";
            SqlParameter[] parameters = {
                new SqlParameter("@MaHoaDon", maHoaDon)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                if (data.Rows.Count > 0)
                {
                    hd = CreateHoaDonFromRow(data.Rows[0]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy hóa đơn: " + ex.Message);
            }

            return hd;
        }

        /// <summary>
        /// Lấy hóa đơn chưa thanh toán của bàn
        /// </summary>
        public HoaDon GetUnpaidByTable(int maBan)
        {
            HoaDon hd = null;
            string query = "SELECT * FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = N'Chưa thanh toán'";
            SqlParameter[] parameters = {
                new SqlParameter("@MaBan", maBan)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                if (data.Rows.Count > 0)
                {
                    hd = CreateHoaDonFromRow(data.Rows[0]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy hóa đơn chưa thanh toán: " + ex.Message);
            }

            return hd;
        }

        /// <summary>
        /// Thêm hóa đơn mới
        /// </summary>
        public int Insert(HoaDon hoaDon)
        {
            string query = @"INSERT INTO HoaDon (MaBan, NgayTao, TongTien, GiamGia, ThanhTien, TrangThai, GhiChu, PhuongThucThanhToan) 
                           VALUES (@MaBan, @NgayTao, @TongTien, @GiamGia, @ThanhTien, @TrangThai, @GhiChu, @PhuongThucThanhToan);
                           SELECT CAST(SCOPE_IDENTITY() as int)";
            SqlParameter[] parameters = {
                new SqlParameter("@MaBan", hoaDon.MaBan),
                new SqlParameter("@NgayTao", hoaDon.NgayTao),
                new SqlParameter("@TongTien", hoaDon.TongTien),
                new SqlParameter("@GiamGia", hoaDon.GiamGia),
                new SqlParameter("@ThanhTien", hoaDon.ThanhTien),
                new SqlParameter("@TrangThai", hoaDon.TrangThai),
                new SqlParameter("@GhiChu", hoaDon.GhiChu ?? (object)DBNull.Value),
                new SqlParameter("@PhuongThucThanhToan", hoaDon.PhuongThucThanhToan ?? (object)DBNull.Value)
            };

            try
            {
                object result = DatabaseHelper.Instance.ExecuteScalar(query, parameters);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật hóa đơn
        /// </summary>
        public bool Update(HoaDon hoaDon)
        {
            string query = @"UPDATE HoaDon SET MaBan = @MaBan, NgayTao = @NgayTao, TongTien = @TongTien, 
                           GiamGia = @GiamGia, ThanhTien = @ThanhTien, TrangThai = @TrangThai, 
                           GhiChu = @GhiChu, PhuongThucThanhToan = @PhuongThucThanhToan 
                           WHERE MaHoaDon = @MaHoaDon";
            SqlParameter[] parameters = {
                new SqlParameter("@MaHoaDon", hoaDon.MaHoaDon),
                new SqlParameter("@MaBan", hoaDon.MaBan),
                new SqlParameter("@NgayTao", hoaDon.NgayTao),
                new SqlParameter("@TongTien", hoaDon.TongTien),
                new SqlParameter("@GiamGia", hoaDon.GiamGia),
                new SqlParameter("@ThanhTien", hoaDon.ThanhTien),
                new SqlParameter("@TrangThai", hoaDon.TrangThai),
                new SqlParameter("@GhiChu", hoaDon.GhiChu ?? (object)DBNull.Value),
                new SqlParameter("@PhuongThucThanhToan", hoaDon.PhuongThucThanhToan ?? (object)DBNull.Value)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Thanh toán hóa đơn
        /// </summary>
        public bool ThanhToan(int maHoaDon, string phuongThucThanhToan)
        {
            string query = @"UPDATE HoaDon SET TrangThai = N'Đã thanh toán', 
                           PhuongThucThanhToan = @PhuongThucThanhToan 
                           WHERE MaHoaDon = @MaHoaDon";
            SqlParameter[] parameters = {
                new SqlParameter("@MaHoaDon", maHoaDon),
                new SqlParameter("@PhuongThucThanhToan", phuongThucThanhToan)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thanh toán hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa hóa đơn
        /// </summary>
        public bool Delete(int maHoaDon)
        {
            string query = "DELETE FROM HoaDon WHERE MaHoaDon = @MaHoaDon";
            SqlParameter[] parameters = {
                new SqlParameter("@MaHoaDon", maHoaDon)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy danh sách hóa đơn theo ngày
        /// </summary>
        public List<HoaDon> GetByDate(DateTime tuNgay, DateTime denNgay)
        {
            List<HoaDon> list = new List<HoaDon>();
            string query = "SELECT * FROM HoaDon WHERE NgayTao >= @TuNgay AND NgayTao <= @DenNgay ORDER BY NgayTao DESC";
            SqlParameter[] parameters = {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1).AddSeconds(-1))
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                foreach (DataRow row in data.Rows)
                {
                    HoaDon hd = CreateHoaDonFromRow(row);
                    list.Add(hd);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy hóa đơn theo ngày: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Helper method: Tạo đối tượng HoaDon từ DataRow
        /// </summary>
        private HoaDon CreateHoaDonFromRow(DataRow row)
        {
            return new HoaDon
            {
                MaHoaDon = Convert.ToInt32(row["MaHoaDon"]),
                MaBan = Convert.ToInt32(row["MaBan"]),
                NgayTao = Convert.ToDateTime(row["NgayTao"]),
                TongTien = Convert.ToDecimal(row["TongTien"]),
                GiamGia = Convert.ToDecimal(row["GiamGia"]),
                ThanhTien = Convert.ToDecimal(row["ThanhTien"]),
                TrangThai = row["TrangThai"].ToString(),
                GhiChu = row["GhiChu"] != DBNull.Value ? row["GhiChu"].ToString() : null,
                PhuongThucThanhToan = row["PhuongThucThanhToan"] != DBNull.Value ? row["PhuongThucThanhToan"].ToString() : null,
                // Giả định giảm giá là theo số tiền nếu không có thông tin cụ thể
                IsGiamGiaTheoPhantTram = false
            };
        }
    }
}
