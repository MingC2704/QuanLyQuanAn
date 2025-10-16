using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.DAL.DAO
{
    /// <summary>
    /// Lớp truy xuất dữ liệu Bàn từ database
    /// </summary>
    public class BanDAO
    {
        private static volatile BanDAO instance;
        private static readonly object lockObject = new object();

        public static BanDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new BanDAO();
                        }
                    }
                }
                return instance;
            }
        }

        private BanDAO() { }

        /// <summary>
        /// Lấy tất cả bàn
        /// </summary>
        public List<Ban> GetAll()
        {
            List<Ban> list = new List<Ban>();
            string query = "SELECT * FROM Ban ORDER BY MaBan";

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query);

                foreach (DataRow row in data.Rows)
                {
                    Ban ban = new Ban
                    {
                        MaBan = Convert.ToInt32(row["MaBan"]),
                        TenBan = row["TenBan"].ToString(),
                        SoChoNgoi = Convert.ToInt32(row["SoChoNgoi"]),
                        TrangThai = row["TrangThai"].ToString(),
                        ViTri = row["ViTri"]?.ToString(),
                        GioVao = row["GioVao"] != DBNull.Value ? Convert.ToDateTime(row["GioVao"]) : (DateTime?)null
                    };
                    list.Add(ban);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách bàn: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Lấy bàn theo mã
        /// </summary>
        public Ban GetByID(int maBan)
        {
            Ban ban = null;
            string query = "SELECT * FROM Ban WHERE MaBan = @MaBan";
            SqlParameter[] parameters = {
                new SqlParameter("@MaBan", maBan)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                if (data.Rows.Count > 0)
                {
                    DataRow row = data.Rows[0];
                    ban = new Ban
                    {
                        MaBan = Convert.ToInt32(row["MaBan"]),
                        TenBan = row["TenBan"].ToString(),
                        SoChoNgoi = Convert.ToInt32(row["SoChoNgoi"]),
                        TrangThai = row["TrangThai"].ToString(),
                        ViTri = row["ViTri"]?.ToString(),
                        GioVao = row["GioVao"] != DBNull.Value ? Convert.ToDateTime(row["GioVao"]) : (DateTime?)null
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thông tin bàn: " + ex.Message);
            }

            return ban;
        }

        /// <summary>
        /// Lấy danh sách bàn trống
        /// </summary>
        public List<Ban> GetAvailableTables()
        {
            List<Ban> list = new List<Ban>();
            string query = "SELECT * FROM Ban WHERE TrangThai = N'Trống' ORDER BY MaBan";

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query);

                foreach (DataRow row in data.Rows)
                {
                    Ban ban = new Ban
                    {
                        MaBan = Convert.ToInt32(row["MaBan"]),
                        TenBan = row["TenBan"].ToString(),
                        SoChoNgoi = Convert.ToInt32(row["SoChoNgoi"]),
                        TrangThai = row["TrangThai"].ToString(),
                        ViTri = row["ViTri"]?.ToString(),
                        GioVao = row["GioVao"] != DBNull.Value ? Convert.ToDateTime(row["GioVao"]) : (DateTime?)null
                    };
                    list.Add(ban);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách bàn trống: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Cập nhật trạng thái bàn
        /// </summary>
        public bool UpdateStatus(int maBan, string trangThai, DateTime? gioVao = null)
        {
            string query = "UPDATE Ban SET TrangThai = @TrangThai, GioVao = @GioVao WHERE MaBan = @MaBan";
            SqlParameter[] parameters = {
                new SqlParameter("@MaBan", maBan),
                new SqlParameter("@TrangThai", trangThai),
                new SqlParameter("@GioVao", gioVao ?? (object)DBNull.Value)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật trạng thái bàn: " + ex.Message);
            }
        }

        /// <summary>
        /// Thêm bàn mới
        /// </summary>
        public bool Insert(Ban ban)
        {
            string query = @"INSERT INTO Ban (TenBan, SoChoNgoi, TrangThai, ViTri, GioVao) 
                           VALUES (@TenBan, @SoChoNgoi, @TrangThai, @ViTri, @GioVao)";
            SqlParameter[] parameters = {
                new SqlParameter("@TenBan", ban.TenBan),
                new SqlParameter("@SoChoNgoi", ban.SoChoNgoi),
                new SqlParameter("@TrangThai", ban.TrangThai),
                new SqlParameter("@ViTri", ban.ViTri ?? (object)DBNull.Value),
                new SqlParameter("@GioVao", ban.GioVao ?? (object)DBNull.Value)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm bàn: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật bàn
        /// </summary>
        public bool Update(Ban ban)
        {
            string query = @"UPDATE Ban SET TenBan = @TenBan, SoChoNgoi = @SoChoNgoi, 
                           TrangThai = @TrangThai, ViTri = @ViTri, GioVao = @GioVao 
                           WHERE MaBan = @MaBan";
            SqlParameter[] parameters = {
                new SqlParameter("@MaBan", ban.MaBan),
                new SqlParameter("@TenBan", ban.TenBan),
                new SqlParameter("@SoChoNgoi", ban.SoChoNgoi),
                new SqlParameter("@TrangThai", ban.TrangThai),
                new SqlParameter("@ViTri", ban.ViTri ?? (object)DBNull.Value),
                new SqlParameter("@GioVao", ban.GioVao ?? (object)DBNull.Value)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật bàn: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa bàn
        /// </summary>
        public bool Delete(int maBan)
        {
            string query = "DELETE FROM Ban WHERE MaBan = @MaBan";
            SqlParameter[] parameters = {
                new SqlParameter("@MaBan", maBan)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa bàn: " + ex.Message);
            }
        }
    }
}
