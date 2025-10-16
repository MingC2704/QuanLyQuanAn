using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.DAL.DAO
{
    /// <summary>
    /// Lớp truy xuất dữ liệu Danh Mục từ database
    /// </summary>
    public class DanhMucDAO
    {
        private static volatile DanhMucDAO instance;
        private static readonly object lockObject = new object();

        public static DanhMucDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new DanhMucDAO();
                        }
                    }
                }
                return instance;
            }
        }

        private DanhMucDAO() { }

        /// <summary>
        /// Lấy tất cả danh mục
        /// </summary>
        public List<DanhMuc> GetAll()
        {
            List<DanhMuc> list = new List<DanhMuc>();
            string query = "SELECT * FROM DanhMuc ORDER BY MaDanhMuc";

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query);

                foreach (DataRow row in data.Rows)
                {
                    DanhMuc dm = new DanhMuc
                    {
                        MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                        TenDanhMuc = row["TenDanhMuc"].ToString(),
                        MauSac = row["MauSac"]?.ToString() ?? "#64B464",
                        MoTa = row["MoTa"]?.ToString()
                    };
                    list.Add(dm);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách danh mục: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Lấy danh mục theo mã
        /// </summary>
        public DanhMuc GetByID(int maDanhMuc)
        {
            DanhMuc dm = null;
            string query = "SELECT * FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc";
            SqlParameter[] parameters = {
                new SqlParameter("@MaDanhMuc", maDanhMuc)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                if (data.Rows.Count > 0)
                {
                    DataRow row = data.Rows[0];
                    dm = new DanhMuc
                    {
                        MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                        TenDanhMuc = row["TenDanhMuc"].ToString(),
                        MauSac = row["MauSac"]?.ToString() ?? "#64B464",
                        MoTa = row["MoTa"]?.ToString()
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh mục: " + ex.Message);
            }

            return dm;
        }

        /// <summary>
        /// Thêm danh mục mới
        /// </summary>
        public bool Insert(DanhMuc danhMuc)
        {
            string query = "INSERT INTO DanhMuc (TenDanhMuc, MauSac, MoTa) VALUES (@TenDanhMuc, @MauSac, @MoTa)";
            SqlParameter[] parameters = {
                new SqlParameter("@TenDanhMuc", danhMuc.TenDanhMuc),
                new SqlParameter("@MauSac", danhMuc.MauSac ?? "#64B464"),
                new SqlParameter("@MoTa", danhMuc.MoTa ?? (object)DBNull.Value)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm danh mục: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật danh mục
        /// </summary>
        public bool Update(DanhMuc danhMuc)
        {
            string query = "UPDATE DanhMuc SET TenDanhMuc = @TenDanhMuc, MauSac = @MauSac, MoTa = @MoTa WHERE MaDanhMuc = @MaDanhMuc";
            SqlParameter[] parameters = {
                new SqlParameter("@MaDanhMuc", danhMuc.MaDanhMuc),
                new SqlParameter("@TenDanhMuc", danhMuc.TenDanhMuc),
                new SqlParameter("@MauSac", danhMuc.MauSac ?? "#64B464"),
                new SqlParameter("@MoTa", danhMuc.MoTa ?? (object)DBNull.Value)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật danh mục: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa danh mục
        /// </summary>
        public bool Delete(int maDanhMuc)
        {
            string query = "DELETE FROM DanhMuc WHERE MaDanhMuc = @MaDanhMuc";
            SqlParameter[] parameters = {
                new SqlParameter("@MaDanhMuc", maDanhMuc)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa danh mục: " + ex.Message);
            }
        }
    }
}
