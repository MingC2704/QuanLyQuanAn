using System;
using System.Collections.Generic;
using QuanLyQuanAn.DAL.Models;
using QuanLyQuanAn.DAL.DAO;

namespace QuanLyQuanAn.BUS
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ Bàn
    /// </summary>
    public class BanBUS
    {
        private static volatile BanBUS instance;
        private static readonly object lockObject = new object();

        public static BanBUS Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new BanBUS();
                        }
                    }
                }
                return instance;
            }
        }

        private BanBUS() { }

        /// <summary>
        /// Lấy tất cả bàn
        /// </summary>
        public List<Ban> GetAll()
        {
            try
            {
                return BanDAO.Instance.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy danh sách bàn: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy bàn theo mã
        /// </summary>
        public Ban GetByID(int maBan)
        {
            try
            {
                if (maBan <= 0)
                    throw new Exception("Mã bàn không hợp lệ");

                return BanDAO.Instance.GetByID(maBan);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy thông tin bàn: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy danh sách bàn trống
        /// </summary>
        public List<Ban> GetAvailableTables()
        {
            try
            {
                return BanDAO.Instance.GetAvailableTables();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy bàn trống: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật trạng thái bàn
        /// </summary>
        public bool UpdateStatus(int maBan, string trangThai, DateTime? gioVao = null)
        {
            try
            {
                if (maBan <= 0)
                    throw new Exception("Mã bàn không hợp lệ");

                if (string.IsNullOrWhiteSpace(trangThai))
                    throw new Exception("Trạng thái không được để trống");

                // Validate trạng thái hợp lệ
                if (trangThai != "Trống" && trangThai != "Có khách" && trangThai != "Đã đặt")
                    throw new Exception("Trạng thái không hợp lệ");

                return BanDAO.Instance.UpdateStatus(maBan, trangThai, gioVao);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Cập nhật trạng thái bàn: " + ex.Message);
            }
        }

        /// <summary>
        /// Thêm bàn mới
        /// </summary>
        public bool Insert(Ban ban)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(ban.TenBan))
                    throw new Exception("Tên bàn không được để trống");

                if (ban.SoChoNgoi <= 0)
                    throw new Exception("Số chỗ ngồi phải lớn hơn 0");

                return BanDAO.Instance.Insert(ban);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Thêm bàn: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật bàn
        /// </summary>
        public bool Update(Ban ban)
        {
            try
            {
                // Validate
                if (ban.MaBan <= 0)
                    throw new Exception("Mã bàn không hợp lệ");

                if (string.IsNullOrWhiteSpace(ban.TenBan))
                    throw new Exception("Tên bàn không được để trống");

                if (ban.SoChoNgoi <= 0)
                    throw new Exception("Số chỗ ngồi phải lớn hơn 0");

                return BanDAO.Instance.Update(ban);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Cập nhật bàn: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa bàn
        /// </summary>
        public bool Delete(int maBan)
        {
            try
            {
                if (maBan <= 0)
                    throw new Exception("Mã bàn không hợp lệ");

                return BanDAO.Instance.Delete(maBan);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Xóa bàn: " + ex.Message);
            }
        }
    }
}
