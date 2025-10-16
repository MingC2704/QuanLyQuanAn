using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.DAL.DAO
{
    /// <summary>
    /// Lớp truy xuất dữ liệu Chi Tiết Hóa Đơn từ database
    /// </summary>
    public class ChiTietHoaDonDAO
    {
        private static volatile ChiTietHoaDonDAO instance;
        private static readonly object lockObject = new object();

        public static ChiTietHoaDonDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new ChiTietHoaDonDAO();
                        }
                    }
                }
                return instance;
            }
        }

        private ChiTietHoaDonDAO() { }

        /// <summary>
        /// Lấy chi tiết hóa đơn theo mã hóa đơn
        /// </summary>
        public List<ChiTietHoaDon> GetByHoaDon(int maHoaDon)
        {
            List<ChiTietHoaDon> list = new List<ChiTietHoaDon>();
            
            // ✅ SỬA: JOIN với MonAn để lấy TenMonAn
            string query = @"SELECT ct.*, ma.TenMonAn 
                           FROM ChiTietHoaDon ct
                           INNER JOIN MonAn ma ON ct.MaMonAn = ma.MaMonAn
                           WHERE ct.MaHoaDon = @MaHoaDon 
                           ORDER BY ct.ThoiGianGoi";
            
            SqlParameter[] parameters = {
                new SqlParameter("@MaHoaDon", maHoaDon)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                foreach (DataRow row in data.Rows)
                {
                    ChiTietHoaDon ct = CreateChiTietFromRow(row);
                    list.Add(ct);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy chi tiết hóa đơn: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Lấy chi tiết hóa đơn theo mã
        /// </summary>
        public ChiTietHoaDon GetByID(int maChiTiet)
        {
            ChiTietHoaDon ct = null;
            
            // ✅ SỬA: JOIN với MonAn để lấy TenMonAn
            string query = @"SELECT ct.*, ma.TenMonAn 
                           FROM ChiTietHoaDon ct
                           INNER JOIN MonAn ma ON ct.MaMonAn = ma.MaMonAn
                           WHERE ct.MaChiTiet = @MaChiTiet";
            
            SqlParameter[] parameters = {
                new SqlParameter("@MaChiTiet", maChiTiet)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                if (data.Rows.Count > 0)
                {
                    ct = CreateChiTietFromRow(data.Rows[0]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy chi tiết hóa đơn: " + ex.Message);
            }

            return ct;
        }

        /// <summary>
        /// Thêm chi tiết hóa đơn
        /// </summary>
        public int Insert(ChiTietHoaDon chiTiet)
        {
            // ✅ SỬA: Không insert TenMonAn vì không có trong database
            string query = @"INSERT INTO ChiTietHoaDon (MaHoaDon, MaMonAn, SoLuong, DonGia, ThanhTien, GhiChu, ThoiGianGoi) 
                           VALUES (@MaHoaDon, @MaMonAn, @SoLuong, @DonGia, @ThanhTien, @GhiChu, @ThoiGianGoi);
                           SELECT CAST(SCOPE_IDENTITY() as int)";
            SqlParameter[] parameters = {
                new SqlParameter("@MaHoaDon", chiTiet.MaHoaDon),
                new SqlParameter("@MaMonAn", chiTiet.MaMonAn),
                new SqlParameter("@SoLuong", chiTiet.SoLuong),
                new SqlParameter("@DonGia", chiTiet.DonGia),
                new SqlParameter("@ThanhTien", chiTiet.ThanhTien),
                new SqlParameter("@GhiChu", chiTiet.GhiChu ?? (object)DBNull.Value),
                new SqlParameter("@ThoiGianGoi", chiTiet.ThoiGianGoi)
            };

            try
            {
                object result = DatabaseHelper.Instance.ExecuteScalar(query, parameters);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm chi tiết hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật chi tiết hóa đơn
        /// </summary>
        public bool Update(ChiTietHoaDon chiTiet)
        {
            // ✅ SỬA: Không update TenMonAn
            string query = @"UPDATE ChiTietHoaDon SET MaHoaDon = @MaHoaDon, MaMonAn = @MaMonAn, 
                           SoLuong = @SoLuong, DonGia = @DonGia, 
                           ThanhTien = @ThanhTien, GhiChu = @GhiChu, ThoiGianGoi = @ThoiGianGoi 
                           WHERE MaChiTiet = @MaChiTiet";
            SqlParameter[] parameters = {
                new SqlParameter("@MaChiTiet", chiTiet.MaChiTiet),
                new SqlParameter("@MaHoaDon", chiTiet.MaHoaDon),
                new SqlParameter("@MaMonAn", chiTiet.MaMonAn),
                new SqlParameter("@SoLuong", chiTiet.SoLuong),
                new SqlParameter("@DonGia", chiTiet.DonGia),
                new SqlParameter("@ThanhTien", chiTiet.ThanhTien),
                new SqlParameter("@GhiChu", chiTiet.GhiChu ?? (object)DBNull.Value),
                new SqlParameter("@ThoiGianGoi", chiTiet.ThoiGianGoi)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật chi tiết hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật số lượng
        /// </summary>
        public bool UpdateSoLuong(int maChiTiet, int soLuong)
        {
            string query = @"UPDATE ChiTietHoaDon SET SoLuong = @SoLuong, ThanhTien = DonGia * @SoLuong 
                           WHERE MaChiTiet = @MaChiTiet";
            SqlParameter[] parameters = {
                new SqlParameter("@MaChiTiet", maChiTiet),
                new SqlParameter("@SoLuong", soLuong)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật số lượng: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa chi tiết hóa đơn
        /// </summary>
        public bool Delete(int maChiTiet)
        {
            string query = "DELETE FROM ChiTietHoaDon WHERE MaChiTiet = @MaChiTiet";
            SqlParameter[] parameters = {
                new SqlParameter("@MaChiTiet", maChiTiet)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa chi tiết hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa tất cả chi tiết của hóa đơn
        /// </summary>
        public bool DeleteByHoaDon(int maHoaDon)
        {
            string query = "DELETE FROM ChiTietHoaDon WHERE MaHoaDon = @MaHoaDon";
            SqlParameter[] parameters = {
                new SqlParameter("@MaHoaDon", maHoaDon)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa chi tiết hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Helper method: Tạo đối tượng ChiTietHoaDon từ DataRow
        /// </summary>
        private ChiTietHoaDon CreateChiTietFromRow(DataRow row)
        {
            return new ChiTietHoaDon
            {
                MaChiTiet = Convert.ToInt32(row["MaChiTiet"]),
                MaHoaDon = Convert.ToInt32(row["MaHoaDon"]),
                MaMonAn = Convert.ToInt32(row["MaMonAn"]),
                TenMonAn = row["TenMonAn"].ToString(),
                SoLuong = Convert.ToInt32(row["SoLuong"]),
                DonGia = Convert.ToDecimal(row["DonGia"]),
                ThanhTien = Convert.ToDecimal(row["ThanhTien"]),
                GhiChu = row["GhiChu"]?.ToString(),
                ThoiGianGoi = Convert.ToDateTime(row["ThoiGianGoi"])
            };
        }
    }
}
