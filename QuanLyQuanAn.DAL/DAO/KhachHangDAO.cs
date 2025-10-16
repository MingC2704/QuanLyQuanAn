using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanAn.DAL.Models;

namespace QuanLyQuanAn.DAL.DAO
{
    /// <summary>
    /// Lớp truy xuất dữ liệu Khách Hàng từ database
    /// </summary>
    public class KhachHangDAO
    {
        private static volatile KhachHangDAO instance;
        private static readonly object lockObject = new object();

        public static KhachHangDAO Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new KhachHangDAO();
                        }
                    }
                }
                return instance;
            }
        }

        private KhachHangDAO() { }

        /// <summary>
        /// Tìm khách hàng theo số điện thoại
        /// </summary>
        public KhachHang GetByPhone(string soDienThoai)
        {
            KhachHang kh = null;
            string query = "SELECT * FROM KhachHang WHERE SoDienThoai = @SoDienThoai";
            SqlParameter[] parameters = {
                new SqlParameter("@SoDienThoai", soDienThoai)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                if (data.Rows.Count > 0)
                {
                    kh = CreateKhachHangFromRow(data.Rows[0]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm khách hàng: " + ex.Message);
            }

            return kh;
        }

        /// <summary>
        /// Lấy khách hàng theo mã
        /// </summary>
        public KhachHang GetByID(int maKhachHang)
        {
            KhachHang kh = null;
            string query = "SELECT * FROM KhachHang WHERE MaKhachHang = @MaKhachHang";
            SqlParameter[] parameters = {
                new SqlParameter("@MaKhachHang", maKhachHang)
            };

            try
            {
                DataTable data = DatabaseHelper.Instance.ExecuteQuery(query, parameters);

                if (data.Rows.Count > 0)
                {
                    kh = CreateKhachHangFromRow(data.Rows[0]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy khách hàng: " + ex.Message);
            }

            return kh;
        }

        /// <summary>
        /// Thêm khách hàng mới
        /// </summary>
        public int Insert(KhachHang khachHang)
        {
            string query = @"INSERT INTO KhachHang (TenKhachHang, SoDienThoai, Email, DiemTichLuy, LoaiThanhVien, NgayDangKy, NgaySinhNhat, GhiChu)
                           VALUES (@TenKhachHang, @SoDienThoai, @Email, @DiemTichLuy, @LoaiThanhVien, @NgayDangKy, @NgaySinhNhat, @GhiChu);
                           SELECT CAST(SCOPE_IDENTITY() as int)";
            
            SqlParameter[] parameters = {
                new SqlParameter("@TenKhachHang", khachHang.TenKhachHang),
                new SqlParameter("@SoDienThoai", khachHang.SoDienThoai),
                new SqlParameter("@Email", khachHang.Email ?? (object)DBNull.Value),
                new SqlParameter("@DiemTichLuy", khachHang.DiemTichLuy),
                new SqlParameter("@LoaiThanhVien", khachHang.LoaiThanhVien),
                new SqlParameter("@NgayDangKy", khachHang.NgayDangKy),
                new SqlParameter("@NgaySinhNhat", khachHang.NgaySinhNhat.HasValue ? (object)khachHang.NgaySinhNhat.Value : DBNull.Value),
                new SqlParameter("@GhiChu", khachHang.GhiChu ?? (object)DBNull.Value)
            };

            try
            {
                object result = DatabaseHelper.Instance.ExecuteScalar(query, parameters);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm khách hàng: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật điểm tích lũy
        /// </summary>
        public bool UpdateDiem(int maKhachHang, int diemMoi)
        {
            string query = @"UPDATE KhachHang SET DiemTichLuy = @DiemMoi WHERE MaKhachHang = @MaKhachHang";
            SqlParameter[] parameters = {
                new SqlParameter("@MaKhachHang", maKhachHang),
                new SqlParameter("@DiemMoi", diemMoi)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật điểm: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật loại thành viên
        /// </summary>
        public bool UpdateLoaiThanhVien(int maKhachHang, string loaiThanhVien)
        {
            string query = @"UPDATE KhachHang SET LoaiThanhVien = @LoaiThanhVien WHERE MaKhachHang = @MaKhachHang";
            SqlParameter[] parameters = {
                new SqlParameter("@MaKhachHang", maKhachHang),
                new SqlParameter("@LoaiThanhVien", loaiThanhVien)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật loại thành viên: " + ex.Message);
            }
        }

        /// <summary>
        /// Lưu lịch sử giao dịch điểm
        /// </summary>
        public bool SaveLichSuDiem(int maKhachHang, int? maHoaDon, string loaiGiaoDich, int diemThayDoi, int diemTruoc, int diemSau, string ghiChu)
        {
            string query = @"INSERT INTO LichSuDiem (MaKhachHang, MaHoaDon, LoaiGiaoDich, DiemThayDoi, DiemTruoc, DiemSau, NgayGiaoDich, GhiChu)
                           VALUES (@MaKhachHang, @MaHoaDon, @LoaiGiaoDich, @DiemThayDoi, @DiemTruoc, @DiemSau, GETDATE(), @GhiChu)";
            
            SqlParameter[] parameters = {
                new SqlParameter("@MaKhachHang", maKhachHang),
                new SqlParameter("@MaHoaDon", maHoaDon.HasValue ? (object)maHoaDon.Value : DBNull.Value),
                new SqlParameter("@LoaiGiaoDich", loaiGiaoDich),
                new SqlParameter("@DiemThayDoi", diemThayDoi),
                new SqlParameter("@DiemTruoc", diemTruoc),
                new SqlParameter("@DiemSau", diemSau),
                new SqlParameter("@GhiChu", ghiChu ?? (object)DBNull.Value)
            };

            try
            {
                return DatabaseHelper.Instance.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lưu lịch sử điểm: " + ex.Message);
            }
        }

        /// <summary>
        /// Helper: Tạo đối tượng KhachHang từ DataRow
        /// </summary>
        private KhachHang CreateKhachHangFromRow(DataRow row)
        {
            return new KhachHang
            {
                MaKhachHang = Convert.ToInt32(row["MaKhachHang"]),
                TenKhachHang = row["TenKhachHang"].ToString(),
                SoDienThoai = row["SoDienThoai"].ToString(),
                Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null,
                DiemTichLuy = Convert.ToInt32(row["DiemTichLuy"]),
                LoaiThanhVien = row["LoaiThanhVien"].ToString(),
                NgayDangKy = Convert.ToDateTime(row["NgayDangKy"]),
                NgaySinhNhat = row["NgaySinhNhat"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["NgaySinhNhat"]) : null,
                GhiChu = row["GhiChu"] != DBNull.Value ? row["GhiChu"].ToString() : null
            };
        }
    }
}
