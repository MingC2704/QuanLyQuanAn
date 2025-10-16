using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.DAL.DAO
{
    /// <summary>
    /// Lớp truy xuất dữ liệu Món Ăn từ database
    /// </summary>
    public class MonAnDAO
    {
        private static volatile MonAnDAO instance;
        private static readonly object lockObject = new object();

        public static MonAnDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new MonAnDAO();
                        }
                    }
                }
                return instance;
            }
        }

        private MonAnDAO() { }

        /// <summary>
        /// Lấy tất cả món ăn
        /// </summary>
        public List<MonAn> GetAll()
        {
            List<MonAn> list = new List<MonAn>();
            string query = "SELECT * FROM MonAn ORDER BY TenMonAn";

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query);

                foreach (DataRow row in data.Rows)
                {
                    MonAn ma = new MonAn
                    {
                        MaMonAn = Convert.ToInt32(row["MaMonAn"]),
                        TenMonAn = row["TenMonAn"].ToString(),
                        MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                        DonGia = Convert.ToDecimal(row["DonGia"]),
                        HinhAnh = row["HinhAnh"] != DBNull.Value ? row["HinhAnh"].ToString() : null,
                        MoTa = row["MoTa"] != DBNull.Value ? row["MoTa"].ToString() : null,
                        TrangThai = row["TrangThai"] != DBNull.Value ? row["TrangThai"].ToString() : "Còn"
                    };
                    list.Add(ma);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách món ăn: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Lấy món ăn theo danh mục
        /// </summary>
        public List<MonAn> GetByCategory(int maDanhMuc)
        {
            List<MonAn> list = new List<MonAn>();
            string query = "SELECT * FROM MonAn WHERE MaDanhMuc = @MaDanhMuc AND TrangThai = N'Còn' ORDER BY TenMonAn";
            SqlParameter[] parameters = {
                new SqlParameter("@MaDanhMuc", maDanhMuc)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                foreach (DataRow row in data.Rows)
                {
                    MonAn ma = new MonAn
                    {
                        MaMonAn = Convert.ToInt32(row["MaMonAn"]),
                        TenMonAn = row["TenMonAn"].ToString(),
                        MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                        DonGia = Convert.ToDecimal(row["DonGia"]),
                        HinhAnh = row["HinhAnh"] != DBNull.Value ? row["HinhAnh"].ToString() : null,
                        MoTa = row["MoTa"] != DBNull.Value ? row["MoTa"].ToString() : null,
                        TrangThai = row["TrangThai"] != DBNull.Value ? row["TrangThai"].ToString() : "Còn"
                    };
                    list.Add(ma);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy món ăn theo danh mục: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Lấy món ăn theo mã
        /// </summary>
        public MonAn GetByID(int maMonAn)
        {
            MonAn ma = null;
            string query = "SELECT * FROM MonAn WHERE MaMonAn = @MaMonAn";
            SqlParameter[] parameters = {
                new SqlParameter("@MaMonAn", maMonAn)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                if (data.Rows.Count > 0)
                {
                    DataRow row = data.Rows[0];
                    ma = new MonAn
                    {
                        MaMonAn = Convert.ToInt32(row["MaMonAn"]),
                        TenMonAn = row["TenMonAn"].ToString(),
                        MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                        DonGia = Convert.ToDecimal(row["DonGia"]),
                        HinhAnh = row["HinhAnh"] != DBNull.Value ? row["HinhAnh"].ToString() : null,
                        MoTa = row["MoTa"] != DBNull.Value ? row["MoTa"].ToString() : null,
                        TrangThai = row["TrangThai"] != DBNull.Value ? row["TrangThai"].ToString() : "Còn"
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy món ăn: " + ex.Message);
            }

            return ma;
        }

        /// <summary>
        /// Tìm kiếm món ăn theo tên
        /// </summary>
        public List<MonAn> Search(string keyword)
        {
            List<MonAn> list = new List<MonAn>();
            string query = "SELECT * FROM MonAn WHERE TenMonAn LIKE @Keyword ORDER BY TenMonAn";
            SqlParameter[] parameters = {
                new SqlParameter("@Keyword", "%" + keyword + "%")
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                foreach (DataRow row in data.Rows)
                {
                    MonAn ma = new MonAn
                    {
                        MaMonAn = Convert.ToInt32(row["MaMonAn"]),
                        TenMonAn = row["TenMonAn"].ToString(),
                        MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                        DonGia = Convert.ToDecimal(row["DonGia"]),
                        HinhAnh = row["HinhAnh"] != DBNull.Value ? row["HinhAnh"].ToString() : null,
                        MoTa = row["MoTa"] != DBNull.Value ? row["MoTa"].ToString() : null,
                        TrangThai = row["TrangThai"] != DBNull.Value ? row["TrangThai"].ToString() : "Còn"
                    };
                    list.Add(ma);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm món ăn: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Thêm món ăn mới
        /// </summary>
        public bool Insert(MonAn monAn)
        {
            string query = @"INSERT INTO MonAn (TenMonAn, MaDanhMuc, DonGia, HinhAnh, MoTa, TrangThai) 
                           VALUES (@TenMonAn, @MaDanhMuc, @DonGia, @HinhAnh, @MoTa, @TrangThai)";
            SqlParameter[] parameters = {
                new SqlParameter("@TenMonAn", monAn.TenMonAn),
                new SqlParameter("@MaDanhMuc", monAn.MaDanhMuc),
                new SqlParameter("@DonGia", monAn.DonGia),
                new SqlParameter("@HinhAnh", string.IsNullOrEmpty(monAn.HinhAnh) ? (object)DBNull.Value : monAn.HinhAnh),
                new SqlParameter("@MoTa", string.IsNullOrEmpty(monAn.MoTa) ? (object)DBNull.Value : monAn.MoTa),
                new SqlParameter("@TrangThai", string.IsNullOrEmpty(monAn.TrangThai) ? "Còn" : monAn.TrangThai)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm món ăn: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật món ăn
        /// </summary>
        public bool Update(MonAn monAn)
        {
            string query = @"UPDATE MonAn SET TenMonAn = @TenMonAn, MaDanhMuc = @MaDanhMuc, 
                           DonGia = @DonGia, HinhAnh = @HinhAnh, MoTa = @MoTa, TrangThai = @TrangThai 
                           WHERE MaMonAn = @MaMonAn";
            SqlParameter[] parameters = {
                new SqlParameter("@MaMonAn", monAn.MaMonAn),
                new SqlParameter("@TenMonAn", monAn.TenMonAn),
                new SqlParameter("@MaDanhMuc", monAn.MaDanhMuc),
                new SqlParameter("@DonGia", monAn.DonGia),
                new SqlParameter("@HinhAnh", string.IsNullOrEmpty(monAn.HinhAnh) ? (object)DBNull.Value : monAn.HinhAnh),
                new SqlParameter("@MoTa", string.IsNullOrEmpty(monAn.MoTa) ? (object)DBNull.Value : monAn.MoTa),
                new SqlParameter("@TrangThai", string.IsNullOrEmpty(monAn.TrangThai) ? "Còn" : monAn.TrangThai)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật món ăn: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa món ăn
        /// </summary>
        public bool Delete(int maMonAn)
        {
            string query = "DELETE FROM MonAn WHERE MaMonAn = @MaMonAn";
            SqlParameter[] parameters = {
                new SqlParameter("@MaMonAn", maMonAn)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa món ăn: " + ex.Message);
            }
        }
    }
}
