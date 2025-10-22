using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.DAL.DAO
{
    /// <summary>
    /// L?p truy xu?t d? li?u User t? database
    /// </summary>
    public class UserDAO
    {
        private static volatile UserDAO instance;
        private static readonly object lockObject = new object();

        public static UserDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new UserDAO();
                        }
                    }
                }
                return instance;
            }
        }

        private UserDAO() { }

        /// <summary>
        /// ??ng nh?p
        /// </summary>
        public User Login(string taiKhoan, string matKhau)
        {
            string query = @"SELECT * FROM Users 
                           WHERE TaiKhoan = @TaiKhoan 
                           AND MatKhau = @MatKhau 
                           AND TrangThai = 1";
            
            SqlParameter[] parameters = {
                new SqlParameter("@TaiKhoan", taiKhoan),
                new SqlParameter("@MatKhau", matKhau)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                if (data.Rows.Count > 0)
                {
                    return CreateUserFromRow(data.Rows[0]);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("L?i khi ??ng nh?p: " + ex.Message);
            }
        }

        /// <summary>
        /// Ki?m tra tài kho?n ?ã t?n t?i ch?a
        /// </summary>
        public bool CheckTaiKhoanExists(string taiKhoan)
        {
            string query = "SELECT COUNT(*) FROM Users WHERE TaiKhoan = @TaiKhoan";
            SqlParameter[] parameters = {
                new SqlParameter("@TaiKhoan", taiKhoan)
            };

            try
            {
                int count = Convert.ToInt32(DatabaseHelper.Instance.ExecuteScalar(query, parameters));
                return count > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("L?i khi ki?m tra tài kho?n: " + ex.Message);
            }
        }

        /// <summary>
        /// ??ng ký user m?i
        /// </summary>
        public bool Register(User user)
        {
            string query = @"INSERT INTO Users (TaiKhoan, MatKhau, HoTen, Email, SoDienThoai, VaiTro, TrangThai, NgayTao)
                           VALUES (@TaiKhoan, @MatKhau, @HoTen, @Email, @SoDienThoai, @VaiTro, @TrangThai, @NgayTao)";
            
            SqlParameter[] parameters = {
                new SqlParameter("@TaiKhoan", user.TaiKhoan),
                new SqlParameter("@MatKhau", user.MatKhau),
                new SqlParameter("@HoTen", user.HoTen ?? (object)DBNull.Value),
                new SqlParameter("@Email", user.Email ?? (object)DBNull.Value),
                new SqlParameter("@SoDienThoai", user.SoDienThoai ?? (object)DBNull.Value),
                new SqlParameter("@VaiTro", user.VaiTro),
                new SqlParameter("@TrangThai", user.TrangThai),
                new SqlParameter("@NgayTao", user.NgayTao)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("L?i khi ??ng ký: " + ex.Message);
            }
        }

        /// <summary>
        /// ??i m?t kh?u
        /// </summary>
        public bool ChangePassword(int maUser, string matKhauCu, string matKhauMoi)
        {
            string query = @"UPDATE Users 
                           SET MatKhau = @MatKhauMoi, NgayCapNhat = @NgayCapNhat
                           WHERE MaUser = @MaUser AND MatKhau = @MatKhauCu";
            
            SqlParameter[] parameters = {
                new SqlParameter("@MaUser", maUser),
                new SqlParameter("@MatKhauCu", matKhauCu),
                new SqlParameter("@MatKhauMoi", matKhauMoi),
                new SqlParameter("@NgayCapNhat", DateTime.Now)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("L?i khi ??i m?t kh?u: " + ex.Message);
            }
        }

        /// <summary>
        /// T?o User object t? DataRow
        /// </summary>
        private User CreateUserFromRow(DataRow row)
        {
            return new User
            {
                MaUser = Convert.ToInt32(row["MaUser"]),
                TaiKhoan = row["TaiKhoan"].ToString(),
                MatKhau = row["MatKhau"].ToString(),
                HoTen = row["HoTen"] != DBNull.Value ? row["HoTen"].ToString() : null,
                Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null,
                SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"].ToString() : null,
                VaiTro = row["VaiTro"].ToString(),
                TrangThai = Convert.ToBoolean(row["TrangThai"]),
                NgayTao = Convert.ToDateTime(row["NgayTao"]),
                NgayCapNhat = row["NgayCapNhat"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["NgayCapNhat"]) : null
            };
        }
    }
}
